using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Unity.BossRoom.Gameplay.UI
{
    public class CreateRoomUI : MonoBehaviour
    {
        [SerializeField] InputField m_RoomNameInputField;
        [SerializeField] GameObject m_LoadingIndicatorObject;
        [SerializeField] Toggle m_IsPrivate;
        [SerializeField] CanvasGroup m_CanvasGroup;
        [SerializeField] InputField m_JoinCodeInputField;
        [Inject] LobbyUIMediator m_LobbyUIMediator;

        void Awake()
        {
            EnableLobbyUI();
        }

        void EnableLobbyUI()
        {
            m_LoadingIndicatorObject.SetActive(false);
        }

        public void OnCreateClick()
        {
            m_LobbyUIMediator.CreateRoomRequest(m_RoomNameInputField.text, m_JoinCodeInputField.text);
        }

        public void Show()
        {
            m_CanvasGroup.alpha = 1f;
            m_CanvasGroup.blocksRaycasts = true;
            m_RoomNameInputField.text = GetRandomName();
        }

        public void Hide()
        {
            m_CanvasGroup.alpha = 0f;
            m_CanvasGroup.blocksRaycasts = false;
        }

        private string GetRandomName()
        {
            int index = Random.Range(0, _gameList.Count);
            int num = Random.Range(1000, 9999); 
            return $"{_gameList[index]}-{num}"; 
        }

        // 房间名称
        private List<string> _gameList = new()
        {
            "帕斯卡契约",
            "海盗王国",
            "炉石传说",
            "崩坏3",
            "剑网3指尖江湖",
            "闪耀暖暖",
            "明日方舟",
            "江南百景图",
            "卷轴",
            "空洞骑士",
            "劳拉Go",
            "王者荣耀",
            "原神",
            "逆水寒",
            "星穹铁道",
            "龙之谷2",
            "新神魔大陆",
            "战歌竞技场",
            "风云岛行动",
            "一人之下",
            "非常英雄",
            "秦时明月世界",
            "高能手办团",
            "非常英雄救世奇缘",
            "永劫无间",
            "黎明之海",
            "超级巴基球",
            "地表法则：先遣者",
            "苏醒之路",
            "鬼谷八荒",
            "我们决定去火星",
            "纪元: 变异",
        };
    }
}
