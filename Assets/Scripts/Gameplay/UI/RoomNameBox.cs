using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.BossRoom.LocalRoomInfo;
using VContainer;

namespace Unity.BossRoom.Gameplay.UI
{
    public class RoomNameBox : MonoBehaviour
    {
        [SerializeField]
        TextMeshProUGUI m_RoomNameText;
        [SerializeField]
        Button m_CopyToClipboardButton;
        
        LocalRoom m_LocalRoom;
        string m_RoomCode;
        private string m_RoomName;
        private string m_JoinCode;

        [Inject]
        private void InjectDependencies(LocalRoom localRoom)
        {
            m_LocalRoom = localRoom;
            m_LocalRoom.changed += UpdateUI;
        }

        void Awake()
        {
            UpdateUI(m_LocalRoom);
        }

        private void OnDestroy()
        {
            m_LocalRoom.changed -= UpdateUI;
        }

        private void UpdateUI(LocalRoom localRoom)
        {
            m_RoomName = localRoom.RoomName;
            if (!string.IsNullOrEmpty(localRoom.JoinCode))
            {
                m_JoinCode = localRoom.JoinCode;
                m_RoomNameText.text = $"队伍名称: {m_RoomName}\n队伍暗号: {m_JoinCode}";
            }
            else
            {
                m_RoomNameText.text = $"队伍名称: {m_RoomName}";
            }
            gameObject.SetActive(true);

            /*// TODO暂时不展示RoomUUID，等待RoomCode功能上线
            if (!string.IsNullOrEmpty(localRoom.RoomCode))
            {
                m_RoomCode = localRoom.RoomCode;
                m_RoomNameText.text = $"RoomUUID: {m_RoomCode}";
                gameObject.SetActive(true);
                // Unity WebGL 不支持剪贴板。屏蔽按钮
#if UNITY_WEBGL && !UNITY_EDITOR
                m_CopyToClipboardButton.gameObject.SetActive(false);
#else
                m_CopyToClipboardButton.gameObject.SetActive(true);
#endif
            }
            else
            {
                gameObject.SetActive(false);
            }*/
        }

        public void CopyToClipboard()
        {
            GUIUtility.systemCopyBuffer = m_RoomCode;
        }
    }
}
