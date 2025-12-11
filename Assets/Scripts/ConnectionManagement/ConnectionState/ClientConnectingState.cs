using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Sync.Relay.Model;
using UnityEngine;

namespace Unity.BossRoom.ConnectionManagement
{
    /// <summary>
    /// Connection state corresponding to when a client is attempting to connect to a server. Starts the client when
    /// entering. If successful, transitions to the ClientConnected state. If not, transitions to the Offline state.
    /// </summary>
    class ClientConnectingState : OnlineState
    {
        protected ConnectionMethodBase m_ConnectionMethod;

        public ClientConnectingState Configure(ConnectionMethodBase baseConnectionMethod)
        {
            m_ConnectionMethod = baseConnectionMethod;
            return this;
        }

        public override void Enter()
        {
#pragma warning disable 4014
            ConnectClientAsync();
#pragma warning restore 4014
        }

        public override void Exit() { }

        public override void OnClientConnected(ulong _)
        {
            m_ConnectStatusPublisher.Publish(ConnectStatus.Success);
            m_ConnectionManager.ChangeState(m_ConnectionManager.m_ClientConnected);
        }

        public override void OnClientDisconnect(ulong _)
        {
            Debug.Log("Client disconnected during connection process.");
            // client ID is for sure ours here
            // StartingClientFailed();
        }

        public override void OnClientStopped(bool isHost)
        {
            Debug.Log("Client stopped during connection process. IsHost: " + isHost);
            // m_ConnectStatusPublisher.Publish(ConnectStatus.StartClientFailed);
            // m_ConnectionManager.ChangeState(m_ConnectionManager.m_Offline);
            StartingClientFailed();
        }

        public override void OnConnectToRelayServer(uint code, RelayRoom room)
        {
            Debug.Log("OnConnectToRelayServer, code: " + code);
            switch (code)
            {
                case (uint)RelayCode.OK:
                    break;
                case (uint)RelayCode.InvalidJoinCode:
                    m_ConnectStatusPublisher.Publish((ConnectStatus.InvalidJoinCode));
                    break;
                case (uint)RelayCode.MaxPlayersExceeded:
                    m_ConnectStatusPublisher.Publish((ConnectStatus.ServerFull));
                    break;
                case (uint)RelayCode.RoomClosed:
                    m_ConnectStatusPublisher.Publish((ConnectStatus.RoomClosed));
                    break;
                default:
                    m_ConnectStatusPublisher.Publish((ConnectStatus.GenericDisconnect));
                    break;
            }
            
            if(code != (uint)RelayCode.OK)
            {
                m_ConnectionManager.ChangeState(m_ConnectionManager.m_Offline);
            }
        }

        void StartingClientFailed()
        {
            Debug.Log("Client failed to start.");
            var disconnectReason = m_ConnectionManager.NetworkManager.DisconnectReason;
            if (string.IsNullOrEmpty(disconnectReason))
            {
                m_ConnectStatusPublisher.Publish(ConnectStatus.StartClientFailed);
            }
            else
            {
                var connectStatus = JsonUtility.FromJson<ConnectStatus>(disconnectReason);
                m_ConnectStatusPublisher.Publish(connectStatus);
            }
            m_ConnectionManager.ChangeState(m_ConnectionManager.m_Offline);
        }


        internal async Task ConnectClientAsync()
        {
            try
            {
                m_ConnectionMethod.SetupClientConnection();
                
                if (!m_ConnectionManager.NetworkManager.StartClient())
                {
                    throw new Exception("NetworkManager StartClient failed");
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Error connecting client, see following exception");
                Debug.LogException(e);
                StartingClientFailed();
                throw;
            }
        }
    }
}
