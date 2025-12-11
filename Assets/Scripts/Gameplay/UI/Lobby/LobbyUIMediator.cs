using System.Collections.Generic;
using Unity.BossRoom.Gameplay.Configuration;
using TMPro;
using Unity.BossRoom.ConnectionManagement;
using Unity.BossRoom.Infrastructure;
using Unity.BossRoom.Utils;
using Unity.Netcode;
using Unity.Sync.Relay.Lobby;
using Unity.Sync.Relay.Model;
using Unity.Sync.Relay.Transport.Netcode;
using UnityEngine;
using Unity.BossRoom.LocalRoomInfo;
using Unity.BossRoom.LocalRoomInfo.Messages;
using VContainer;

namespace Unity.BossRoom.Gameplay.UI
{
    public class LobbyUIMediator : MonoBehaviour
    {
        [SerializeField] CanvasGroup m_CanvasGroup;
        [SerializeField] JoinRoomUI m_JoinRoomUI;
        [SerializeField] CreateRoomUI m_CreateRoomUI;
        [SerializeField] UITinter m_JoinToggleHighlight;
        [SerializeField] UITinter m_JoinToggleTabBlocker;
        [SerializeField] UITinter m_CreateToggleHighlight;
        [SerializeField] UITinter m_CreateToggleTabBlocker;
        [SerializeField] TextMeshProUGUI m_PlayerNameLabel;
        [SerializeField] GameObject m_LoadingSpinner;

        LocalRoomUser m_LocalUser;
        LocalRoom m_LocalRoom;
        NameGenerationData m_NameGenerationData;
        ConnectionManager m_ConnectionManager;
        ISubscriber<ConnectStatus> m_ConnectStatusSubscriber;
        
        [Inject] IPublisher<RoomListFetchedMessage> m_RoomListFetchedPub;

        const string k_DefaultRoomName = "Sync-BossRoom";
        const string k_DefaultLobbyNamespace = "BossRoom";

        [Inject]
        void InjectDependenciesAndInitialize(
            LocalRoomUser localUser,
            LocalRoom localRoom,
            NameGenerationData nameGenerationData,
            ISubscriber<ConnectStatus> connectStatusSub,
            ConnectionManager connectionManager
        )
        {
            m_NameGenerationData = nameGenerationData;
            m_LocalUser = localUser;
            m_LocalRoom = localRoom;
            m_ConnectionManager = connectionManager;
            m_ConnectStatusSubscriber = connectStatusSub;
            RegenerateName();

            m_ConnectStatusSubscriber.Subscribe(OnConnectStatus);
        }

        void OnConnectStatus(ConnectStatus status)
        {
            if (status != ConnectStatus.Success)
            {
                UnblockUIAfterLoadingIsComplete();
            }
        }

        void OnDestroy()
        {
            m_ConnectStatusSubscriber?.Unsubscribe(OnConnectStatus);
        }

        public void CreateRoomRequest(string roomName, string joinCode)
        {
            BlockUIWhileLoadingIsInProgress();
            
            if (string.IsNullOrEmpty(roomName))
            {
                roomName = k_DefaultRoomName; 
            }
            
            var createRoomRequest = new CreateRoomRequest()
            {
                Name = roomName,
                MaxPlayers = m_ConnectionManager.MaxConnectedPlayers, // 选填项，默认值为0，表示不设上限
                PlayerId = m_LocalUser.ID,
                Visibility = joinCode != "" ? LobbyRoomVisibility.Private : LobbyRoomVisibility.Public, // 选填项，默认值为Public，如果选择Private，则必须带上JoinCode
                Namespace = k_DefaultLobbyNamespace, // 选填项，默认值为"Default"
                JoinCode = joinCode, // 选填项，如果Visibility为Private，则必须带上JoinCode
            };
            
            StartCoroutine(LobbyService.AsyncCreateRoom(createRoomRequest, OnRoomCreated));
        }
        
        public void QueryRoomRequest(bool blockUI)
        {
            if (blockUI)
            {
                BlockUIWhileLoadingIsInProgress();
            }

            var listRoomRequest = new ListRoomRequest()
            {
                Namespace = k_DefaultLobbyNamespace,
                Statuses = new List<LobbyRoomStatus>()
                {
                    LobbyRoomStatus.Ready,
                },
                Start = 0,
                Count = 100,
            };
            
            StartCoroutine(LobbyService.AsyncListRoom(listRoomRequest, response => 
            {
                OnRoomListGot(response, blockUI);
            }));
        }

        private void OnRoomListGot(ListRoomResponse response, bool blockUI)
        {
            if (response.Code != (uint)RelayCode.OK)
            {
                Debug.Log("List Room Fail By Lobby Service, code: " + response.Code);
                UnblockUIAfterLoadingIsComplete();
                return;
            }
            
            var retLst = LocalRoom.CreateLocalRooms(response);
            
            m_RoomListFetchedPub.Publish(new RoomListFetchedMessage(retLst));
            
            if (blockUI)
            {
                UnblockUIAfterLoadingIsComplete();
            }
        }

        public void JoinRoomRequest(string roomUuid, string joinCode)
        {
            BlockUIWhileLoadingIsInProgress();
            
            StartCoroutine(LobbyService.AsyncQueryRoom(roomUuid, response =>
            {
                OnRoomInfoGot(response, joinCode);
            }));
        }

        private void OnRoomInfoGot(QueryRoomResponse response, string joinCode)
        {
            if (response.Code == (uint)RelayCode.OK)
            {
                // TODO
                if (response.Visibility == LobbyRoomVisibility.Private)
                {
                    response.JoinCode = joinCode;
                }
                
                // 需要在连接到Relay服务器之前，设置好房间信息
                NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().SetRoomData(response);
                
                m_LocalRoom.RoomUuid = response.RoomUuid;
                m_LocalRoom.RoomCode = response.RoomUuid;// TODO RoomCode not supported yet, use RoomUuid instead
                m_LocalRoom.JoinCode = response.JoinCode;
                m_LocalRoom.RoomName = response.Name;

                Debug.Log("Joining Room: " + response.RoomUuid);
                m_ConnectionManager.StartClient(m_LocalUser.DisplayName);
            }
            else
            {
                Debug.Log("Query Room Fail By Lobby Service, code: " + response.Code);
                UnblockUIAfterLoadingIsComplete();
            }
        }
        
        private void OnRoomCreated(CreateRoomResponse response)
        {
            if (response.Code == (uint)RelayCode.OK)
            {
                // 需要在连接到Relay服务器之前，设置好房间信息
                m_ConnectionManager.NetworkManager.GetComponent<RelayTransportNetcode>().SetRoomData(response);
                
                m_LocalUser.IsHost = true;
                m_LocalRoom.RoomUuid = response.RoomUuid;
                m_LocalRoom.RoomCode = response.RoomUuid;// TODO RoomCode not supported yet, use RoomUuid instead for now
                m_LocalRoom.JoinCode = response.JoinCode;
                m_LocalRoom.RoomName = response.Name;
                
                Debug.Log($"Room created by user: {response.OwnerId} and room uuid is {response.RoomUuid}");
                m_ConnectionManager.StartHost(m_LocalUser.DisplayName);
            }
            else
            {
                Debug.Log("Create Room Fail By Lobby Service, code: " + response.Code);
                UnblockUIAfterLoadingIsComplete();
            }
        }
        
        private void SetPlayerInfo()
        {
            m_LocalUser.ID = PlayerIdGenerator.Instance.PlayerId;
            m_LocalRoom.AddUser(m_LocalUser);
            Debug.Log("setup player info, id: " + m_LocalUser.ID + ", name: " + m_LocalUser.DisplayName);
            m_ConnectionManager.NetworkManager.GetComponent<RelayTransportNetcode>().SetPlayerData(m_LocalUser.ID, m_LocalUser.DisplayName);
        }

        public void Show()
        {
            m_CanvasGroup.alpha = 1f;
            m_CanvasGroup.blocksRaycasts = true;
        }

        public void Hide()
        {
            m_CanvasGroup.alpha = 0f;
            m_CanvasGroup.blocksRaycasts = false;
            m_CreateRoomUI.Hide();
            m_JoinRoomUI.Hide();
        }

        public void ToggleJoinRoomUI()
        {
            m_JoinRoomUI.Show();
            m_CreateRoomUI.Hide();
            m_JoinToggleHighlight.SetToColor(1);
            m_JoinToggleTabBlocker.SetToColor(1);
            m_CreateToggleHighlight.SetToColor(0);
            m_CreateToggleTabBlocker.SetToColor(0);
        }

        public void ToggleCreateRoomUI()
        {
            m_JoinRoomUI.Hide();
            m_CreateRoomUI.Show();
            m_JoinToggleHighlight.SetToColor(0);
            m_JoinToggleTabBlocker.SetToColor(0);
            m_CreateToggleHighlight.SetToColor(1);
            m_CreateToggleTabBlocker.SetToColor(1);
        }

        public void RegenerateName()
        {
            m_LocalUser.DisplayName = m_NameGenerationData.GenerateName();
            m_PlayerNameLabel.text = m_LocalUser.DisplayName;
            SetPlayerInfo();
        }

        void BlockUIWhileLoadingIsInProgress()
        {
            m_CanvasGroup.interactable = false;
            m_LoadingSpinner.SetActive(true);
        }

        void UnblockUIAfterLoadingIsComplete()
        {
            //this callback can happen after we've already switched to a different scene
            //in that case the canvas group would be null
            if (m_CanvasGroup != null)
            {
                m_CanvasGroup.interactable = true;
                m_LoadingSpinner.SetActive(false);
            }
        }
    }
}
