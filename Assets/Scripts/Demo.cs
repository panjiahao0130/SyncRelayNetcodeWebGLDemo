using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Sync.Relay;
using Unity.Sync.Relay.Lobby;
using Unity.Sync.Relay.Model;
using Unity.Sync.Relay.Transport.Netcode;

public class Demo : MonoBehaviour
{
    private string playerUuid;
    private string playerName;

    // Start()会在第一帧Update()之前被调用
    private void Start()
    {
        // 需要在创建或加入房间之前，设置好玩家信息
        // PlayerUuid是Unique ID，用于表明用户的身份
        // PlayerName是用户名
        playerUuid = Guid.NewGuid().ToString();
        playerName =  "Player-" + playerUuid;
        NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().SetPlayerData(playerUuid, playerName);

        // 需要在创建或加入房间之前，配置好回调函数
        var callbacks = new RelayCallbacks();
        callbacks.RegisterConnectToRelayServer(OnConnectToRelayServer);
        callbacks.RegisterSetHeartbeat(OnSetHeartBeat);
        NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().SetCallbacks(callbacks);
    }

    public void OnConnectToRelayServer(uint code, RelayRoom room)
    {
        Debug.Log("OnConnectToRelayServer Called");
        if (code == (uint)RelayCode.OK)
        {
            Debug.LogFormat("Connect To Relay Server Succeed. ( Room : {0} )", room.Name);
        }
        else
        {
            Debug.LogFormat("Connect To Relay Server Failed with Code {0}.", code);
        }
    }

    public void OnSetHeartBeat(uint code, uint timeout)
    {
        Debug.Log("OnSetHeartBeat Called");
        Debug.LogFormat("Code {0} Timeout {1}", code, timeout);
    }

    // 以Server身份加入游戏
    public void OnStartServerButton()
    {
        // 异步创建房间
        StartCoroutine(LobbyService.AsyncCreateRoom(new CreateRoomRequest()
        {
            Name = "Demo",
            Namespace = "Unity",
            MaxPlayers = 4, // 选填项，默认值为0，表示不设上限
            OwnerId = playerUuid, // 必填项，如果当前客户端为房主，需要保证OwnerId的值与SetPlayerData方法中的playerUuid一致
        },( resp) =>
        {
            if ( resp.Code == (uint)RelayCode.OK )
            {
                Debug.Log("Create Room succeed.");
                if (resp.Status == LobbyRoomStatus.ServerAllocated)
                {
                    // 需要在连接到Relay服务器之前，设置好房间信息
                    NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().SetRoomData(resp);
                    // 如果是Private类型的房间，需要开发者自行获取JoinCode，并调用以下方法设置好
                    // NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().SetJoinCode(JoinCode);
                    StartServer();
                }
                else
                {
                    Debug.Log("Room Status Exception : " + resp.Status.ToString());
                }
            }
            else
            {
                Debug.Log("Create Room Fail By Lobby Service");
            }
        }));
    }

    private void StartServer()
    {
        NetworkManager.Singleton.StartServer();
    }

    // 以Host身份加入游戏
    public void OnStartHostButton()
    {
        // 异步创建房间
        StartCoroutine(LobbyService.AsyncCreateRoom(new CreateRoomRequest()
        {
            Name = "Demo",
            Namespace = "Unity",
            MaxPlayers = 4, // 选填项，默认值为0，表示不设上限
            OwnerId = playerUuid, // 必填项，如果当前客户端为房主，需要保证OwnerId的值与SetPlayerData方法中的playerUuid一致
            Visibility = LobbyRoomVisibility.Public, // 选填项，默认值为Public，如果选择Private，则必须带上JoinCode
            // JoinCode = "U", // 选填项，仅在Visibility值为Private时带上
        }, ( resp) =>
        {
            if (resp.Code == (uint)RelayCode.OK)
            {
                Debug.Log("Create Room succeed.");
                if (resp.Status == LobbyRoomStatus.ServerAllocated)
                {
                    // 需要在连接到Relay服务器之前，设置好房间信息
                    NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().SetRoomData(resp);
                    // 如果是Private类型的房间，需要开发者自行获取JoinCode，并调用以下方法设置好
                    // NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().SetJoinCode(JoinCode);
                    StartHost();
                }
                else
                {
                    Debug.Log("Room Status Exception : " + resp.Status.ToString());
                }
            }
            else
            {
                Debug.Log("Create Room Fail By Lobby Service");
            }
        }));
    }

    private void StartHost()
    {
        NetworkManager.Singleton.StartHost();
    }

    // 以Client身份加入游戏
    public void OnStartClientButton()
    {
        // 异步查询房间列表
        StartCoroutine(LobbyService.AsyncListRoom(new ListRoomRequest()
        {
            Start = 0,
            Count = 10,
            // Name = "Demo", // 选填项，可用于房间名的模糊搜索
            // Namespace = "Unity", // 选填项，可用于列出指定Namespace的房间
            Statuses = new List<LobbyRoomStatus>() { LobbyRoomStatus.Ready, LobbyRoomStatus.Running } // 选填项，不填会默认返回Ready状态的房间
        }, ( resp) =>
        {
            if (resp.Code == (uint)RelayCode.OK)
            {
                Debug.Log("List Room succeed.");
                if (resp.Items.Count > 0)
                {
                    foreach (var item in resp.Items)
                    {
                        if (item.Status == LobbyRoomStatus.Ready)
                        {
                            // 异步查询房间信息
                            StartCoroutine(LobbyService.AsyncQueryRoom(item.RoomUuid,
                                ( _resp) =>
                                {
                                    if (_resp.Code == (uint)RelayCode.OK)
                                    {
                                        // 需要在连接到Relay服务器之前，设置好房间信息
                                        NetworkManager.Singleton.GetComponent<RelayTransportNetcode>()
                                            .SetRoomData(_resp);
                                        // 如果是Private类型的房间，需要开发者自行获取JoinCode，并调用以下方法设置好
                                        // NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().SetJoinCode(JoinCode);
                                        StartClient();
                                    }
                                    else
                                    {
                                        Debug.Log("Query Room Fail By Lobby Service");
                                    }
                                }));
                            break;
                        }
                    }
                }
            }
            else
            {
                Debug.Log("List Room Fail By Lobby Service");
            }
        }));
    }

    private void StartClient()
    {
        NetworkManager.Singleton.StartClient();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Debug.Log("Update Player Info");
            var p = NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().GetCurrentPlayer();
            p.Properties.Add("logo", "unity");
            // 更新玩家信息
            NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().UpdatePlayerInfo(p);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("Update Room Custom Properties");
            var p = new Dictionary<string, string>();
            p.Add("logo", "unity");
            // 更新房间属性
            NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().UpdateRoomCustomProperties(p);
        }
    }
}