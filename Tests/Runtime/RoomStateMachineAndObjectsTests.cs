using System;
using NUnit.Framework;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Tests
{
    /// <summary>
    /// Unit tests covering the room state machine, loading readiness barrier, and isolated room objects.
    /// </summary>
    public sealed class RoomStateMachineAndObjectsTests
    {
        private sealed class FakeSimulationWorld : IRoomTickable, IRoomLifecycle, IDisposable
        {
            public bool Attached { get; private set; }
            public bool Detached { get; private set; }
            public bool Disposed { get; private set; }
            public int TickCount { get; private set; }
            public float TotalDeltaTime { get; private set; }
            public RoomId AttachedRoomId { get; private set; }

            public void OnAttached(IRoomInstance room)
            {
                Attached = true;
                AttachedRoomId = room.Id;
            }

            public void OnDetached()
            {
                Detached = true;
            }

            public void Tick(float deltaTime)
            {
                TickCount++;
                TotalDeltaTime += deltaTime;
            }

            public void Dispose()
            {
                Disposed = true;
            }
        }

        /// <summary>
        /// Verifies the full Idle -> Lobby -> Loading -> InGame -> PostGame -> Lobby lifecycle and loading barrier.
        /// </summary>
        [Test]
        public void StateMachine_EnforcesLifecycleAndLoadingBarrier()
        {
            RoomManager manager = new RoomManager();
            IRoomInstance room = manager.CreateRoom(new RoomConfig("Arena", 4));
            PlayerId p1 = PlayerId.FromClientId(1);
            PlayerId p2 = PlayerId.FromClientId(2);
            PlayerId p3 = PlayerId.FromClientId(3);

            Assert.AreEqual(RoomState.Idle, room.State);
            Assert.IsFalse(room.BeginLoading());
            Assert.IsTrue(room.OpenLobby());
            Assert.AreEqual(RoomState.Lobby, room.State);

            Assert.IsTrue(manager.TryJoinRoom(room.Id, new SessionPlayer(p1, "A")));
            Assert.IsTrue(manager.TryJoinRoom(room.Id, new SessionPlayer(p2, "B")));
            Assert.IsTrue(manager.TryJoinRoom(room.Id, new SessionPlayer(p3, "C")));

            Assert.IsTrue(room.SetPlayerLobbyReady(p1, true));
            Assert.IsFalse(room.AreAllPlayersLobbyReady());
            Assert.IsTrue(room.SetPlayerLobbyReady(p2, true));
            Assert.IsTrue(room.SetPlayerLobbyReady(p3, true));
            Assert.IsTrue(room.AreAllPlayersLobbyReady());

            Assert.IsTrue(room.BeginLoading());
            Assert.AreEqual(RoomState.Loading, room.State);

            Assert.IsTrue(room.MarkPlayerLoaded(p1));
            Assert.AreEqual(RoomState.Loading, room.State);
            Assert.IsTrue(room.MarkPlayerLoaded(p2));
            Assert.AreEqual(RoomState.Loading, room.State);

            // Duplicate report from p1 must not bypass p3
            Assert.IsFalse(room.MarkPlayerLoaded(p1));
            Assert.AreEqual(RoomState.Loading, room.State);

            Assert.IsTrue(room.MarkPlayerLoaded(p3));
            Assert.AreEqual(RoomState.InGame, room.State);

            Assert.IsTrue(room.EndGame());
            Assert.AreEqual(RoomState.PostGame, room.State);

            Assert.IsTrue(room.ReturnToLobby());
            Assert.AreEqual(RoomState.Lobby, room.State);
            Assert.IsFalse(room.AreAllPlayersLobbyReady());

            manager.Dispose();
        }

        /// <summary>
        /// Verifies that the loading barrier completes when the last pending player disconnects.
        /// </summary>
        [Test]
        public void LoadingBarrier_CompletesWhenPendingPlayerDisconnects()
        {
            RoomManager manager = new RoomManager();
            IRoomInstance room = manager.CreateRoom(new RoomConfig("Duel", 2));
            PlayerId p1 = PlayerId.FromClientId(10);
            PlayerId p2 = PlayerId.FromClientId(20);

            room.OpenLobby();
            manager.TryJoinRoom(room.Id, new SessionPlayer(p1, "P1"));
            manager.TryJoinRoom(room.Id, new SessionPlayer(p2, "P2"));
            room.BeginLoading();

            room.MarkPlayerLoaded(p1);
            Assert.AreEqual(RoomState.Loading, room.State);

            Assert.IsTrue(manager.TryLeaveRoom(p2, out RoomId leftId));
            Assert.AreEqual(room.Id, leftId);
            Assert.AreEqual(RoomState.InGame, room.State);

            manager.Dispose();
        }

        /// <summary>
        /// Verifies that room-scoped objects tick and dispose independently per room.
        /// </summary>
        [Test]
        public void RoomObjects_TickAndDisposeInIsolation()
        {
            RoomManager manager = new RoomManager();
            IRoomInstance roomA = manager.CreateRoom(new RoomConfig("RoomA", 4));
            IRoomInstance roomB = manager.CreateRoom(new RoomConfig("RoomB", 4));

            FakeSimulationWorld worldA = new FakeSimulationWorld();
            FakeSimulationWorld worldB = new FakeSimulationWorld();

            roomA.Objects.Register(worldA);
            roomB.Objects.Register(worldB);

            Assert.IsTrue(worldA.Attached);
            Assert.AreEqual(roomA.Id, worldA.AttachedRoomId);

            manager.TickAll(0.1f);
            Assert.AreEqual(1, worldA.TickCount);
            Assert.AreEqual(1, worldB.TickCount);

            Assert.IsTrue(manager.DestroyRoom(roomA.Id));
            Assert.IsTrue(worldA.Detached);
            Assert.IsTrue(worldA.Disposed);
            Assert.IsFalse(worldB.Disposed);

            manager.TickAll(0.2f);
            Assert.AreEqual(1, worldA.TickCount);
            Assert.AreEqual(2, worldB.TickCount);

            manager.Dispose();
            Assert.IsTrue(worldB.Disposed);
        }
    }
}