using NUnit.Framework;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Tests
{
    /// <summary>
    /// Unit tests for multi-room isolation, capacity enforcement, and player-to-room routing.
    /// </summary>
    public sealed class RoomManagerTests
    {
        /// <summary>
        /// Verifies room capacity, single-room-per-player constraint, routing, and per-room/per-player custom data.
        /// </summary>
        [Test]
        public void MultiRoom_PreventsDuplicateMembership_EnforcesCapacity_AndRoutesPlayers()
        {
            RoomManager manager = new RoomManager();
            IRoomInstance room1 = manager.CreateRoom(new RoomConfig("Room1", 1));
            IRoomInstance room2 = manager.CreateRoom(new RoomConfig("Room2", 2));
            room1.OpenLobby();
            room2.OpenLobby();

            PlayerId p1 = PlayerId.FromClientId(0UL); // Host clientId 0
            PlayerId p2 = PlayerId.FromClientId(1UL);

            Assert.IsTrue(manager.TryJoinRoom(room1.Id, new SessionPlayer(p1, "Host")));
            Assert.IsFalse(manager.TryJoinRoom(room2.Id, new SessionPlayer(p1, "Host")));
            Assert.IsFalse(manager.TryJoinRoom(room1.Id, new SessionPlayer(p2, "Client")));
            Assert.IsTrue(manager.TryJoinRoom(room2.Id, new SessionPlayer(p2, "Client")));

            Assert.IsTrue(manager.TryGetRoomForPlayer(p1, out IRoomInstance routed1));
            Assert.AreEqual(room1.Id, routed1.Id);

            Assert.IsTrue(manager.TryGetRoomForPlayer(p2, out IRoomInstance routed2));
            Assert.AreEqual(room2.Id, routed2.Id);

            room1.CustomData.Set(12345);
            Assert.IsFalse(room2.CustomData.Contains<int>());

            Assert.IsTrue(room1.TryGetPlayer(p1, out ISessionPlayer hostPlayer));
            hostPlayer.CustomData.Set("Commander");
            Assert.IsTrue(hostPlayer.CustomData.TryGet(out string role));
            Assert.AreEqual("Commander", role);

            manager.Dispose();
        }
    }
}