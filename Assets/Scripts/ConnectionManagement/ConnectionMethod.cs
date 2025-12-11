using System.Threading.Tasks;
using Unity.BossRoom.Utils;
using UnityEngine;

namespace Unity.BossRoom.ConnectionManagement
{
    /// <summary>
    /// ConnectionMethod contains all setup needed to setup NGO to be ready to start a connection, either host or client side.
    /// Please override this abstract class to add a new transport or way of connecting.
    /// </summary>
    public abstract class ConnectionMethodBase
    {
        protected ConnectionManager m_ConnectionManager;
        protected readonly string m_PlayerName;

        /// <summary>
        /// Setup the host connection prior to starting the NetworkManager
        /// </summary>
        /// <returns></returns>
        public abstract void SetupHostConnection();


        /// <summary>
        /// Setup the client connection prior to starting the NetworkManager
        /// </summary>
        /// <returns></returns>
        public abstract void SetupClientConnection();

        public ConnectionMethodBase(ConnectionManager connectionManager, string playerName)
        {
            m_ConnectionManager = connectionManager;
            m_PlayerName = playerName;
        }

        protected void SetConnectionPayload(string playerId, string playerName)
        {
            var payload = JsonUtility.ToJson(new ConnectionPayload()
            {
                playerId = playerId,
                playerName = playerName,
                isDebug = Debug.isDebugBuild
            });

            var payloadBytes = System.Text.Encoding.UTF8.GetBytes(payload);

            m_ConnectionManager.NetworkManager.NetworkConfig.ConnectionData = payloadBytes;
        }
    }

    /// <summary>
    /// UOS Sync's Relay connection setup using the Lobby integration
    /// </summary>
    class ConnectionMethodSync : ConnectionMethodBase
    {
        public ConnectionMethodSync(ConnectionManager connectionManager, string playerName)
            : base(connectionManager, playerName)
        {
            m_ConnectionManager = connectionManager;
        }

        public override void SetupClientConnection()
        {
            SetConnectionPayload(PlayerIdGenerator.Instance.PlayerId, m_PlayerName);
        }

        public override void SetupHostConnection()
        {
            SetConnectionPayload(PlayerIdGenerator.Instance.PlayerId, m_PlayerName); 
        }
    }
}
