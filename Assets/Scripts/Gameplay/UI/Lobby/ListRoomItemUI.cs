using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.BossRoom.LocalRoomInfo;
using VContainer;

namespace Unity.BossRoom.Gameplay.UI
{
    /// <summary>
    /// An individual Room UI in the list of available rooms
    /// </summary>
    public class ListRoomItemUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI m_roomNameText;
        [SerializeField] TextMeshProUGUI m_onlineModeText;
        [SerializeField] TextMeshProUGUI m_playerCountText;

        [SerializeField] private JoinRoomUI m_JoinRoomUI;

        [Inject] LobbyUIMediator m_LobbyUIMediator;

        LocalRoom m_Data;

        public void SetData(LocalRoom data)
        {
            m_Data = data;
            m_roomNameText.SetText(data.RoomName);
            m_onlineModeText.SetText(data.Private ? "需要暗号" : "无需暗号");
            m_playerCountText.SetText($"{data.PlayerCount}/{data.MaxPlayerCount}");
        }

        public void OnClick()
        {
            m_JoinRoomUI.ShowJoinRoomPopup(m_Data);
        }
    }
}
