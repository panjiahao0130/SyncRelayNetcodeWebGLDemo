using System;
using System.Collections.Generic;
using Unity.Sync.Relay.Lobby;
using UnityEngine;

namespace Unity.BossRoom.LocalRoomInfo
{
    /// <summary>
    /// A local wrapper around a lobby's remote data, with additional functionality for providing that data to UI elements and tracking local player objects.
    /// </summary>
    [Serializable]
    public sealed class LocalRoom
    {
        public event Action<LocalRoom> changed;

        /// <summary>
        /// Create a list of new LocalLobbies from the result of a lobby list query.
        /// </summary>
        public static List<LocalRoom> CreateLocalRooms(ListRoomResponse response)
        {
            var retLst = new List<LocalRoom>();
            foreach (var room in response.Items)
            {
                retLst.Add(Create(room));
            }
            return retLst;
        }

        public static LocalRoom Create(LobbyRoom room)
        {
            var data = new LocalRoom();
            data.ApplyRemoteRoomData(room);
            return data;
        }

        Dictionary<string, LocalRoomUser> m_RoomUsers = new();
        public Dictionary<string, LocalRoomUser> RoomUsers => m_RoomUsers;

        public struct RoomData
        {
            public string RoomUuid { get; set; }
            public string RoomCode { get; set; }
            public string JoinCode { get; set; }
            public string Name { get; set; }
            public bool Private { get; set; }
            public uint MaxPlayerCount { get; set; }
            public uint PlayerCount { get; set; }

            public RoomData(RoomData existing)
            {
                RoomUuid = existing.RoomUuid;
                RoomCode = existing.RoomCode;
                JoinCode = existing.JoinCode;
                Name = existing.Name;
                Private = existing.Private;
                MaxPlayerCount = existing.MaxPlayerCount;
                PlayerCount = existing.PlayerCount;
            }

            public RoomData(string roomCode)
            {
                RoomUuid = null;
                RoomCode = roomCode;
                JoinCode = null;
                Name = null;
                Private = false;
                MaxPlayerCount = 0;
                PlayerCount = 0;
            }
        }

        RoomData m_Data;
        public RoomData Data => new RoomData(m_Data);

        public void AddUser(LocalRoomUser user)
        {
            if (!m_RoomUsers.ContainsKey(user.ID))
            {
                DoAddUser(user);
                OnChanged();
            }
        }

        void DoAddUser(LocalRoomUser user)
        {
            m_RoomUsers.Add(user.ID, user);
            user.changed += OnChangedUser;
        }

        public void RemoveUser(LocalRoomUser user)
        {
            DoRemoveUser(user);
            OnChanged();
        }

        void DoRemoveUser(LocalRoomUser user)
        {
            if (!m_RoomUsers.ContainsKey(user.ID))
            {
                Debug.LogWarning($"Player {user.DisplayName}({user.ID}) does not exist in room: {RoomUuid}");
                return;
            }

            m_RoomUsers.Remove(user.ID);
            user.changed -= OnChangedUser;
        }

        void OnChangedUser(LocalRoomUser user)
        {
            OnChanged();
        }

        void OnChanged()
        {
            changed?.Invoke(this);
        }

        public string RoomUuid
        {
            get => m_Data.RoomUuid;
            set
            {
                m_Data.RoomUuid = value;
                OnChanged();
            }
        }

        public string RoomCode
        {
            get => m_Data.RoomCode;
            set
            {
                m_Data.RoomCode = value;
                OnChanged();
            }
        }

        public string JoinCode
        {
            get => m_Data.JoinCode;
            set
            {
                m_Data.JoinCode = value;
                OnChanged();
            }
        }

        public string RoomName
        {
            get => m_Data.Name;
            set
            {
                m_Data.Name = value;
                OnChanged();
            }
        }

        public bool Private
        {
            get => m_Data.Private;
            set
            {
                m_Data.Private = value;
                OnChanged();
            }
        }

        public uint PlayerCount
        {
            get => m_Data.PlayerCount;
            set
            {
                m_Data.PlayerCount = value;
                OnChanged();
            }
        }

        public uint MaxPlayerCount
        {
            get => m_Data.MaxPlayerCount;
            set
            {
                m_Data.MaxPlayerCount = value;
                OnChanged();
            }
        }

        public void CopyDataFrom(RoomData data, Dictionary<string, LocalRoomUser> currUsers)
        {
            m_Data = data;

            if (currUsers == null)
            {
                m_RoomUsers = new Dictionary<string, LocalRoomUser>();
            }
            else
            {
                List<LocalRoomUser> toRemove = new List<LocalRoomUser>();
                foreach (var oldUser in m_RoomUsers)
                {
                    if (currUsers.ContainsKey(oldUser.Key))
                    {
                        oldUser.Value.CopyDataFrom(currUsers[oldUser.Key]);
                    }
                    else
                    {
                        toRemove.Add(oldUser.Value);
                    }
                }

                foreach (var remove in toRemove)
                {
                    DoRemoveUser(remove);
                }

                foreach (var currUser in currUsers)
                {
                    if (!m_RoomUsers.ContainsKey(currUser.Key))
                    {
                        DoAddUser(currUser.Value);
                    }
                }
            }

            OnChanged();
        }

        /*public Dictionary<string, DataObject> GetDataForUnityServices() =>
            new()
            {
                {"RelayJoinCode", new DataObject(DataObject.VisibilityOptions.Public,  JoinCode)}
            };*/

        public void ApplyRemoteRoomData(LobbyRoom room)
        {
            var roomData = new RoomData(); // Technically, this is largely redundant after the first assignment, but it won't do any harm to assign it again.
            roomData.RoomUuid = room.RoomUuid;
            roomData.RoomCode = room.RoomUuid; // TODO RoomCode not supported yet, use RoomUuid instead
            roomData.Private = room.Visibility == LobbyRoomVisibility.Private;
            roomData.Name = room.Name;
            roomData.MaxPlayerCount = room.MaxPlayers;
            roomData.PlayerCount = room.PlayerCount;
            roomData.JoinCode = room.JoinCode;
            
            m_Data = roomData;
        }

        /*public void ApplyRemoteRoomData(RelayRoom room)
        {
            var roomData = new RoomData(); // Technically, this is largely redundant after the first assignment, but it won't do any harm to assign it again.
            roomData.RoomUuid = room.ID;
            roomData.RoomCode = room.ID; // TODO RoomCode not supported yet, use RoomUuid instead
            roomData.Name = room.Name;
            roomData.JoinCode = room.JoinCode;
            
            var lobbyUsers = new Dictionary<string, LocalRoomUser>();
            foreach (var player in room.Players)
            {
                if (LobbyUsers.ContainsKey(player.Value.ID))
                {
                    lobbyUsers.Add(player.Value.ID, LobbyUsers[player.Value.ID]);
                    continue;
                }

                var incomingData = new LocalRoomUser
                {
                    IsHost = room.MasterClientID.Equals(player.Value.ID),
                    DisplayName = player.Value.Name,
                    ID = player.Value.ID,
                };
                
                lobbyUsers.Add(incomingData.ID, incomingData);
            }
            CopyDataFrom(roomData, lobbyUsers);
        }*/

        public void Reset(LocalRoomUser localUser)
        {
            m_Data = new RoomData();
            // m_LobbyUsers = new Dictionary<string, LocalRoomUser>();
            // OnChanged();
            // CopyDataFrom(new RoomData(), new Dictionary<string, LocalRoomUser>());
            AddUser(localUser);
        }
    }
}
