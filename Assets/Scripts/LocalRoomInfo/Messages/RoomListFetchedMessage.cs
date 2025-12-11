using System.Collections.Generic;

namespace Unity.BossRoom.LocalRoomInfo.Messages
{
    public struct RoomListFetchedMessage
    {
        public readonly IReadOnlyList<LocalRoom> LocalRooms;

        public RoomListFetchedMessage(List<LocalRoom> localRooms)
        {
            LocalRooms = localRooms;
        }
    }
}
