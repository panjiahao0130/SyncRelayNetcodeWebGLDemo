using Unity.BossRoom.ConnectionManagement;
using Unity.Multiplayer.Samples.Utilities;
using UnityEngine.SceneManagement;

namespace UUnity.BossRoom.ConnectionManagement
{
    /// <summary>
    /// Connection state corresponding to when the NetworkManager is shut down. From this state we can transition to the
    /// ClientConnecting sate, if starting as a client, or the StartingHost state, if starting as a host.
    /// </summary>
    class OfflineState : ConnectionState
    {
        const string k_MainMenuSceneName = "MainMenu";

        public override void Enter()
        {
            // 在NetCode1.5版本需要手动调用该函数
            // NetworkManager.Singleton.GetComponent<RelayTransportNetcode>().DisconnectLocalClient(); 
            m_ConnectionManager.NetworkManager.Shutdown();
            
            if (SceneManager.GetActiveScene().name != k_MainMenuSceneName)
            {
                SceneLoaderWrapper.Instance.LoadScene(k_MainMenuSceneName, useNetworkSceneManager: false);
            }
            
        }

        public override void Exit() { }
        
        public override void StartHost(string playerName)
        {
            var connectionMethod = new ConnectionMethodSync(m_ConnectionManager, playerName);
            m_ConnectionManager.ChangeState(m_ConnectionManager.m_StartingHost.Configure(connectionMethod));
        }

        public override void StartClient(string playerName)
        {
            var connectionMethod = new ConnectionMethodSync(m_ConnectionManager, playerName);
            m_ConnectionManager.ChangeState(m_ConnectionManager.m_ClientConnecting.Configure(connectionMethod));
        }
    }
}
