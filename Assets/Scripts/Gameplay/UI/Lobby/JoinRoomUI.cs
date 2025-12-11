using System.Collections.Generic;
using Unity.BossRoom.Infrastructure;
using UnityEngine;
using UnityEngine.UI;
using Unity.BossRoom.LocalRoomInfo.Messages;
using VContainer;
using Unity.BossRoom.LocalRoomInfo;
using TMPro;

namespace Unity.BossRoom.Gameplay.UI
{
    /// <summary>
    /// Handles the list of RoomListItemUIs and ensures it stays synchronized with the Room list from the service.
    /// </summary>
    public class JoinRoomUI : MonoBehaviour
    {
        [SerializeField]
        ListRoomItemUI m_ListRoomItemPrototype;
        [SerializeField]
        InputField m_RoomCodeField;
        [SerializeField]
        InputField m_JoinCodeField;
        [SerializeField]
        CanvasGroup m_CanvasGroup;
        [SerializeField]
        Graphic m_EmptyLobbyLabel;
        [SerializeField]
        Button m_JoinRoomButton;
        [SerializeField]
        GameObject m_JoinRoomPopup;
        [SerializeField]
        TextMeshProUGUI m_JoinRoomPopupHintText;
        [SerializeField]
        InputField m_JoinRoomPopupJoinCode;

        IObjectResolver m_Container;
        LobbyUIMediator m_LobbyUIMediator;
        UpdateRunner m_UpdateRunner;

        ISubscriber<RoomListFetchedMessage> m_LocalRoomsRefreshedSub;

        List<ListRoomItemUI> m_RoomListItems = new();
        private LocalRoom m_currentRoom;

        void Awake()
        {
            m_ListRoomItemPrototype.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            if (m_UpdateRunner != null)
            {
                m_UpdateRunner?.Unsubscribe(PeriodicRefresh);
            }
        }

        void OnDestroy()
        {
            m_LocalRoomsRefreshedSub?.Unsubscribe(UpdateUI);
        }

        [Inject]
        void InjectDependenciesAndInitialize(
            IObjectResolver container,
            LobbyUIMediator lobbyUIMediator,
            UpdateRunner updateRunner,

            ISubscriber<RoomListFetchedMessage> localRoomsRefreshedSub)
        {
            m_Container = container;
            m_LobbyUIMediator = lobbyUIMediator;
            m_UpdateRunner = updateRunner;
            m_LocalRoomsRefreshedSub = localRoomsRefreshedSub;
            m_LocalRoomsRefreshedSub.Subscribe(UpdateUI);
        }

        /// <summary>
        /// Added to the InputField component's OnValueChanged callback for the join code text.
        /// </summary>
        public void OnRoomCodeInputTextChanged()
        {
            m_JoinRoomButton.interactable = m_RoomCodeField.text.Length > 0;
        }

        public void OnJoinButtonPressed()
        {
            m_LobbyUIMediator.JoinRoomRequest(m_RoomCodeField.text, m_JoinCodeField.text);
        }

        void PeriodicRefresh(float _)
        {
            //this is a soft refresh without needing to lock the UI and such
            m_LobbyUIMediator.QueryRoomRequest(false);
        }

        public void OnRefresh()
        {
            m_LobbyUIMediator.QueryRoomRequest(true);
        }

        void UpdateUI(RoomListFetchedMessage message)
        {
            EnsureNumberOfActiveUISlots(message.LocalRooms.Count);

            for (var i = 0; i < message.LocalRooms.Count; i++)
            {
                var localLobby = message.LocalRooms[i];
                m_RoomListItems[i].SetData(localLobby);
            }

            if (message.LocalRooms.Count == 0)
            {
                m_EmptyLobbyLabel.enabled = true;
            }
            else
            {
                m_EmptyLobbyLabel.enabled = false;
            }
        }

        void EnsureNumberOfActiveUISlots(int requiredNumber)
        {
            int delta = requiredNumber - m_RoomListItems.Count;

            for (int i = 0; i < delta; i++)
            {
                m_RoomListItems.Add(CreateRoomListItem());
            }

            for (int i = 0; i < m_RoomListItems.Count; i++)
            {
                m_RoomListItems[i].gameObject.SetActive(i < requiredNumber);
            }
        }

        ListRoomItemUI CreateRoomListItem()
        {
            var listItem = Instantiate(m_ListRoomItemPrototype.gameObject, m_ListRoomItemPrototype.transform.parent)
                .GetComponent<ListRoomItemUI>();
            listItem.gameObject.SetActive(true);

            m_Container.Inject(listItem);

            return listItem;
        }

        public void Show()
        {
            m_CanvasGroup.alpha = 1f;
            m_CanvasGroup.blocksRaycasts = true;
            m_RoomCodeField.text = "";
            m_JoinCodeField.text = "";
            m_JoinRoomPopupJoinCode.text = "";
            m_UpdateRunner.Subscribe(PeriodicRefresh, 1f);
        }

        public void Hide()
        {
            m_CanvasGroup.alpha = 0f;
            m_CanvasGroup.blocksRaycasts = false;
            m_UpdateRunner.Unsubscribe(PeriodicRefresh);
            m_JoinRoomPopup.SetActive(false);
        }

        public void ShowJoinRoomPopup(LocalRoom room)
        {
            // set room info
            m_JoinRoomPopupJoinCode.gameObject.SetActive(room.Private);
            m_JoinRoomPopupHintText.text = room.Private ? "请输入队伍暗号": $"加入队伍\"{room.RoomName}\" ？";
            m_currentRoom = room;
            m_JoinRoomPopup.SetActive(true);
        }

        public void JoinSelectedRoom()
        {
            m_LobbyUIMediator.JoinRoomRequest(m_currentRoom.RoomUuid, m_JoinRoomPopupJoinCode.text);
        }
    }
}
