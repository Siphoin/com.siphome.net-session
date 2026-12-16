using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Rooms;
using Siphome.NetSession.Core.Session;
using Siphome.NetSession.Demo;
using Siphome.NetSession.NgoAdapter.Protocol;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.TestTools;

namespace Siphome.NetSession.NgoTests
{
    /// <summary>
    /// End-to-end PlayMode integration tests exercising <see cref="NetSessionSandboxHost"/> and
    /// <see cref="NgoAdapter.NgoNetworkSession"/> over real NGO <see cref="NetworkManager"/> instances.
    /// </summary>
    public sealed class SandboxAndNgoIntegrationTests
    {
        private static ushort _nextPort = 17777;
        private readonly List<GameObject> _spawnedObjects = new List<GameObject>(8);

        /// <summary>
        /// Destroys all spawned test GameObjects and waits two frames so OnDestroy and NGO shutdown complete.
        /// </summary>
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            for (int i = 0; i < _spawnedObjects.Count; i++)
            {
                if (_spawnedObjects[i] != null)
                {
                    if (_spawnedObjects[i].TryGetComponent(out NetSessionSandboxHost host) && host.Session != null)
                    {
                        host.Session.Shutdown();
                    }
                }
            }

            yield return null;

            for (int i = 0; i < _spawnedObjects.Count; i++)
            {
                if (_spawnedObjects[i] != null)
                {
                    UnityEngine.Object.Destroy(_spawnedObjects[i]);
                }
            }

            _spawnedObjects.Clear();
            yield return null;
            yield return null;
        }

        /// <summary>
        /// Verifies that destroying <see cref="NetSessionSandboxHost"/> after missing-NetworkManager Awake does not throw.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_MissingNetworkManager_DestroyDoesNotThrow()
        {
            LogAssert.Expect(LogType.Error, "NetSessionSandboxHost requires a NetworkManager reference or sibling component.");

            GameObject go = new GameObject("SandboxWithoutNM");
            _spawnedObjects.Add(go);
            NetSessionSandboxHost host = go.AddComponent<NetSessionSandboxHost>();
            Assert.IsFalse(host.enabled);

            yield return null;

            UnityEngine.Object.Destroy(go);
            yield return null;

            LogAssert.NoUnexpectedReceived();
        }

        /// <summary>
        /// Verifies that destroying an active Host in InGame (simulating PlayMode exit) cleans up views without exceptions.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_ExitPlayModeWhileInGame_CleansUpViewsWithoutExceptions()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost host = SpawnSandboxNode("HostExitTest", port, "HostPlayer", "ExitRoom");

            Task<LobbyOperationResult> hostTask = host.StartHostAndCreateRoomAsync();
            yield return WaitForTask(hostTask);
            Assert.IsTrue(hostTask.Result.Success, hostTask.Result.ErrorMessage);

            host.Protocol.RequestStartLoading();
            yield return WaitUntil(() => host.Protocol.ClientRoom.State == RoomState.Loading);

            host.Protocol.NotifyClientLoaded();
            yield return WaitUntil(() => host.Protocol.ClientRoom.State == RoomState.InGame);

            host.SendMoveCommand(3.0f, -2.0f);
            yield return WaitUntil(() => host.ClientUnitViews.Count == 1);

            GameObject spawnedView = host.ClientUnitViews[0UL];
            Assert.IsTrue(spawnedView != null);

            UnityEngine.Object.Destroy(host.gameObject);
            yield return null;

            Assert.IsTrue(spawnedView == null);
            LogAssert.NoUnexpectedReceived();
        }

        /// <summary>
        /// Tests the complete Host + Client flow: Lobby, Ready, Loading Barrier, Binary Move/Snapshot, EndGame, ReturnToLobby, Leave.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_HostAndClient_FullLifecycleAndBinaryBusFlow()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost host = SpawnSandboxNode("HostNode", port, "HostUser", "Arena");
            NetSessionSandboxHost client = SpawnSandboxNode("ClientNode", port, "ClientUser", "Arena");

            Task<LobbyOperationResult> hostTask = host.StartHostAndCreateRoomAsync();
            yield return WaitForTask(hostTask);
            Assert.IsTrue(hostTask.Result.Success, hostTask.Result.ErrorMessage);
            Assert.AreEqual(RoomState.Lobby, host.Protocol.ClientRoom.State);

            Task<LobbyOperationResult> joinTask = client.ConnectAndQuickJoinAsync();
            yield return WaitForTask(joinTask);
            Assert.IsTrue(joinTask.Result.Success, joinTask.Result.ErrorMessage);

            yield return WaitUntil(() =>
                host.Protocol.ClientRoom.Players.Count == 2 &&
                client.Protocol.ClientRoom.Players.Count == 2);

            // Toggle ready states and verify replication
            host.Protocol.RequestSetLobbyReady(true);
            client.Protocol.RequestSetLobbyReady(true);
            yield return WaitUntil(() => AreAllSyncedPlayersReady(client.Protocol.ClientRoom, true));

            client.Protocol.RequestSetLobbyReady(false);
            yield return WaitUntil(() => !AreAllSyncedPlayersReady(host.Protocol.ClientRoom, true));

            client.Protocol.RequestSetLobbyReady(true);
            yield return WaitUntil(() => AreAllSyncedPlayersReady(host.Protocol.ClientRoom, true));

            // Transition Lobby -> Loading (Barrier armed for 2 players)
            host.Protocol.RequestStartLoading();
            yield return WaitUntil(() =>
                host.Protocol.ClientRoom.State == RoomState.Loading &&
                client.Protocol.ClientRoom.State == RoomState.Loading);

            host.Protocol.NotifyClientLoaded();
            yield return null;
            yield return null;
            Assert.AreEqual(RoomState.Loading, host.Protocol.ClientRoom.State);

            client.Protocol.NotifyClientLoaded();
            yield return WaitUntil(() =>
                host.Protocol.ClientRoom.State == RoomState.InGame &&
                client.Protocol.ClientRoom.State == RoomState.InGame);

            // Send binary move commands and verify server simulation + room snapshot replication
            host.SendMoveCommand(2.5f, 1.5f);
            client.SendMoveCommand(-3.0f, 4.0f);

            ulong hostRawId = host.Session.LocalPlayerId.Value;
            ulong clientRawId = client.Session.LocalPlayerId.Value;

            yield return WaitUntil(() =>
                client.ClientPositions.TryGetValue(hostRawId, out Vector2 hPos) &&
                Vector2.Distance(hPos, new Vector2(2.5f, 1.5f)) < 0.25f &&
                client.ClientPositions.TryGetValue(clientRawId, out Vector2 cPos) &&
                Vector2.Distance(cPos, new Vector2(-3.0f, 4.0f)) < 0.25f,
                timeoutSeconds: 8f);

            Assert.AreEqual(2, client.ClientUnitViews.Count);
            Assert.AreEqual(2, host.ClientUnitViews.Count);

            // EndGame -> PostGame -> ReturnToLobby
            Assert.IsTrue(host.Session.Rooms.TryGetRoom(host.Protocol.ClientRoom.RoomId, out IRoomInstance hostRoom));
            Assert.IsTrue(hostRoom.EndGame());
            yield return WaitUntil(() =>
                host.Protocol.ClientRoom.State == RoomState.PostGame &&
                client.Protocol.ClientRoom.State == RoomState.PostGame);

            Assert.IsTrue(hostRoom.ReturnToLobby());
            yield return WaitUntil(() =>
                host.Protocol.ClientRoom.State == RoomState.Lobby &&
                client.Protocol.ClientRoom.State == RoomState.Lobby);
            Assert.IsFalse(AreAllSyncedPlayersReady(client.Protocol.ClientRoom, true));

            yield return WaitUntil(() => client.Session.TryGetPingMs(out _));
            Assert.IsTrue(client.Session.TryGetPingMs(out int clientPingMs));
            Assert.GreaterOrEqual(clientPingMs, 0);
            Assert.AreEqual(-1, host.Session.PingMs);

            // Client leaves room
            client.Protocol.RequestLeaveRoom();
            yield return WaitUntil(() =>
                !client.Protocol.ClientRoom.IsInRoom &&
                host.Protocol.ClientRoom.Players.Count == 1);
            Assert.AreEqual(0, client.ClientUnitViews.Count);

            Task shutdownClient = client.ShutdownSessionAsync();
            yield return WaitForTask(shutdownClient);
            Task shutdownHost = host.ShutdownSessionAsync();
            yield return WaitForTask(shutdownHost);
        }

        /// <summary>
        /// Tests Dedicated Server multi-room isolation: querying rooms, joining separate rooms, and isolated snapshots.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_DedicatedServer_MultiRoomIsolation_AndQueryRooms()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost server = SpawnSandboxNode("DedicatedServer", port, "Server", "ServerRoom");
            NetSessionSandboxHost clientA = SpawnSandboxNode("ClientA", port, "Alpha", "RoomA");
            NetSessionSandboxHost clientB = SpawnSandboxNode("ClientB", port, "Beta", "RoomB");

            Assert.IsTrue(server.StartDedicatedServer());
            IRoomInstance room1 = server.ServerCreateLobbyRoom();
            Assert.IsTrue(room1.CustomData.Contains<SandboxRoomMetadataFallback>() == false);

            Assert.IsTrue(clientA.ConnectClientOnly());
            Assert.IsTrue(clientB.ConnectClientOnly());
            yield return WaitUntil(() =>
                clientA.Session.ConnectionState == SessionConnectionState.Connected &&
                clientB.Session.ConnectionState == SessionConnectionState.Connected);

            // Client A queries existing room1 and joins it
            Task<IReadOnlyList<RoomSummary>> queryTask = clientA.Protocol.RequestQueryRoomsAsync();
            yield return WaitForTask(queryTask);
            Assert.AreEqual(1, queryTask.Result.Count);
            Assert.AreEqual(room1.Id, queryTask.Result[0].RoomId);

            Task<LobbyOperationResult> joinATask = clientA.Protocol.RequestJoinRoomAsync(room1.Id, "Alpha");
            yield return WaitForTask(joinATask);
            Assert.IsTrue(joinATask.Result.Success, joinATask.Result.ErrorMessage);

            // Client B creates an independent second room on the same Dedicated Server
            Task<LobbyOperationResult> createBTask = clientB.Protocol.RequestCreateRoomAsync(new RoomConfig("CustomBeta", 4), "Beta");
            yield return WaitForTask(createBTask);
            Assert.IsTrue(createBTask.Result.Success, createBTask.Result.ErrorMessage);
            RoomId room2Id = createBTask.Result.RoomId;

            Assert.AreEqual(2, server.Session.Rooms.RoomCount);
            Assert.AreNotEqual(room1.Id, room2Id);

            // Advance both rooms to InGame independently
            Assert.IsTrue(room1.BeginLoading());
            Assert.IsTrue(server.Session.Rooms.TryGetRoom(room2Id, out IRoomInstance room2));
            Assert.IsTrue(room2.BeginLoading());

            yield return WaitUntil(() =>
                clientA.Protocol.ClientRoom.State == RoomState.Loading &&
                clientB.Protocol.ClientRoom.State == RoomState.Loading);

            clientA.Protocol.NotifyClientLoaded();
            clientB.Protocol.NotifyClientLoaded();

            yield return WaitUntil(() =>
                clientA.Protocol.ClientRoom.State == RoomState.InGame &&
                clientB.Protocol.ClientRoom.State == RoomState.InGame);

            // Client A moves -> only Client A receives Room1 snapshots; Client B never sees Room1 player
            clientA.SendMoveCommand(4.0f, 0f);
            ulong clientARawId = clientA.Session.LocalPlayerId.Value;
            ulong clientBRawId = clientB.Session.LocalPlayerId.Value;

            yield return WaitUntil(() =>
                clientA.ClientPositions.TryGetValue(clientARawId, out Vector2 posA) &&
                Vector2.Distance(posA, new Vector2(4.0f, 0f)) < 0.25f &&
                clientB.ClientPositions.ContainsKey(clientBRawId),
                timeoutSeconds: 8f);

            Assert.IsFalse(clientB.ClientPositions.ContainsKey(clientARawId));
            Assert.AreEqual(1, clientA.ClientPositions.Count);
            Assert.AreEqual(1, clientB.ClientPositions.Count);

            yield return WaitForTask(clientA.ShutdownSessionAsync());
            yield return WaitForTask(clientB.ShutdownSessionAsync());
            yield return WaitForTask(server.ShutdownSessionAsync());
        }

        /// <summary>
        /// Tests that if a client disconnects mid-Loading on a Dedicated Server, the barrier completes for remaining players.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_DedicatedServer_DisconnectDuringLoading_CompletesBarrier()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost server = SpawnSandboxNode("DedicatedServer", port, "Server", "BarrierRoom");
            NetSessionSandboxHost clientA = SpawnSandboxNode("ClientA", port, "Alpha", "BarrierRoom");
            NetSessionSandboxHost clientB = SpawnSandboxNode("ClientB", port, "Beta", "BarrierRoom");

            Assert.IsTrue(server.StartDedicatedServer());
            IRoomInstance room = server.ServerCreateLobbyRoom();

            Task<LobbyOperationResult> joinA = clientA.ConnectAndQuickJoinAsync();
            Task<LobbyOperationResult> joinB = clientB.ConnectAndQuickJoinAsync();
            yield return WaitForTask(joinA);
            yield return WaitForTask(joinB);
            Assert.IsTrue(joinA.Result.Success);
            Assert.IsTrue(joinB.Result.Success);

            yield return WaitUntil(() => room.PlayerCount == 2);
            Assert.IsTrue(room.BeginLoading());
            yield return WaitUntil(() => clientA.Protocol.ClientRoom.State == RoomState.Loading);

            clientA.Protocol.NotifyClientLoaded();
            yield return null;
            Assert.AreEqual(RoomState.Loading, room.State);

            // Disconnect Client B while still awaited at the barrier
            yield return WaitForTask(clientB.ShutdownSessionAsync());

            yield return WaitUntil(() =>
                room.State == RoomState.InGame &&
                clientA.Protocol.ClientRoom.State == RoomState.InGame &&
                clientA.Protocol.ClientRoom.Players.Count == 1);

            yield return WaitForTask(clientA.ShutdownSessionAsync());
            yield return WaitForTask(server.ShutdownSessionAsync());
        }

        /// <summary>
        /// Verifies Dedicated Server EndGame and ReturnToLobby controls stop snapshots, clear room world, and reset readiness.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_DedicatedServer_EndGameAndReturnToLobby_StopsSnapshotsAndClearsWorld()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost server = SpawnSandboxNode("DedicatedServer", port, "Server", "CycleRoom");
            NetSessionSandboxHost client = SpawnSandboxNode("ClientA", port, "Alpha", "CycleRoom");

            Assert.IsTrue(server.StartDedicatedServer());
            IRoomInstance room = server.ServerCreateLobbyRoom();

            Task<LobbyOperationResult> joinTask = client.ConnectAndQuickJoinAsync();
            yield return WaitForTask(joinTask);
            Assert.IsTrue(joinTask.Result.Success, joinTask.Result.ErrorMessage);

            client.Protocol.RequestSetLobbyReady(true);
            yield return WaitUntil(() => AreAllSyncedPlayersReady(client.Protocol.ClientRoom, true));

            Assert.IsTrue(room.BeginLoading());
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.Loading);
            client.Protocol.NotifyClientLoaded();
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.InGame);

            ulong rawId = client.Session.LocalPlayerId.Value;
            client.SendMoveCommand(10f, 0f);
            yield return WaitUntil(() =>
                client.ClientPositions.TryGetValue(rawId, out Vector2 pos) && pos.x > 0.5f);

            // Server button: End (InGame -> PostGame)
            Assert.IsTrue(room.EndGame());
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.PostGame);
            Assert.IsFalse(room.Objects.Contains<RoomInstance>() || room.Objects.Count > 0);

            Vector2 frozenPos = client.ClientPositions[rawId];
            client.SendMoveCommand(-10f, 0f);
            yield return new WaitForSeconds(0.2f);
            Assert.Less(Vector2.Distance(frozenPos, client.ClientPositions[rawId]), 0.001f);

            // Server button: Lobby (PostGame -> Lobby)
            Assert.IsTrue(room.ReturnToLobby());
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.Lobby);
            Assert.IsFalse(client.Protocol.ClientRoom.Players[0].IsLobbyReady);
            Assert.IsFalse(client.Protocol.ClientRoom.Players[0].IsLoaded);

            yield return WaitForTask(client.ShutdownSessionAsync());
            yield return WaitForTask(server.ShutdownSessionAsync());
        }

        /// <summary>
        /// Verifies a full second match round in the same room after returning from PostGame to Lobby.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_HostAndClient_SecondRound_ReinitializesBarrierAndWorld()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost host = SpawnSandboxNode("HostNode", port, "Host", "RematchArena");
            NetSessionSandboxHost client = SpawnSandboxNode("ClientNode", port, "Client", "RematchArena");

            yield return WaitForTask(host.StartHostAndCreateRoomAsync());
            yield return WaitForTask(client.ConnectAndQuickJoinAsync());
            yield return WaitUntil(() => client.Protocol.ClientRoom.Players.Count == 2);

            // Round 1
            host.Protocol.RequestStartLoading();
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.Loading);
            host.Protocol.NotifyClientLoaded();
            client.Protocol.NotifyClientLoaded();
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.InGame);

            Assert.IsTrue(host.Session.Rooms.TryGetRoom(host.Protocol.ClientRoom.RoomId, out IRoomInstance hostRoom));
            Assert.IsTrue(hostRoom.EndGame());
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.PostGame);
            Assert.IsTrue(hostRoom.ReturnToLobby());
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.Lobby);

            // Round 2
            host.Protocol.RequestSetLobbyReady(true);
            client.Protocol.RequestSetLobbyReady(true);
            yield return WaitUntil(() => AreAllSyncedPlayersReady(client.Protocol.ClientRoom, true));

            host.Protocol.RequestStartLoading();
            yield return WaitUntil(() =>
                host.Protocol.ClientRoom.State == RoomState.Loading &&
                client.Protocol.ClientRoom.State == RoomState.Loading);

            host.Protocol.NotifyClientLoaded();
            yield return null;
            Assert.AreEqual(RoomState.Loading, hostRoom.State);

            client.Protocol.NotifyClientLoaded();
            yield return WaitUntil(() =>
                host.Protocol.ClientRoom.State == RoomState.InGame &&
                client.Protocol.ClientRoom.State == RoomState.InGame);

            client.SendMoveCommand(3.0f, -1.5f);
            ulong clientRawId = client.Session.LocalPlayerId.Value;
            yield return WaitUntil(() =>
                host.ClientPositions.TryGetValue(clientRawId, out Vector2 pos) &&
                Vector2.Distance(pos, new Vector2(3.0f, -1.5f)) < 0.25f,
                timeoutSeconds: 8f);

            yield return WaitForTask(client.ShutdownSessionAsync());
            yield return WaitForTask(host.ShutdownSessionAsync());
        }

        /// <summary>
        /// Verifies that non-host clients cannot trigger StartLoading on a server-owned Dedicated Server room.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_DedicatedServer_NonHostStartLoading_IsRejectedByServer()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost server = SpawnSandboxNode("DedicatedServer", port, "Server", "LockedRoom");
            NetSessionSandboxHost client = SpawnSandboxNode("ClientA", port, "Guest", "LockedRoom");

            Assert.IsTrue(server.StartDedicatedServer());
            IRoomInstance room = server.ServerCreateLobbyRoom();

            Task<LobbyOperationResult> joinTask = client.ConnectAndQuickJoinAsync();
            yield return WaitForTask(joinTask);
            Assert.IsTrue(joinTask.Result.Success);
            yield return WaitUntil(() => client.Protocol.ClientRoom.Players.Count == 1);
            Assert.IsFalse(client.Protocol.ClientRoom.Players[0].IsHost);

            client.Protocol.RequestSetLobbyReady(true);
            yield return WaitUntil(() => room.AreAllPlayersLobbyReady());

            client.Protocol.RequestStartLoading();
            yield return new WaitForSeconds(0.2f);

            Assert.AreEqual(RoomState.Lobby, room.State);
            Assert.AreEqual(RoomState.Lobby, client.Protocol.ClientRoom.State);

            yield return WaitForTask(client.ShutdownSessionAsync());
            yield return WaitForTask(server.ShutdownSessionAsync());
        }

        /// <summary>
        /// Verifies client views/state clear on ShutdownSessionAsync and the same node can reconnect cleanly.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_Client_ReconnectAfterShutdown_SucceedsWithoutLeaks()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost host = SpawnSandboxNode("HostNode", port, "Host", "ReconnectRoom");
            NetSessionSandboxHost client = SpawnSandboxNode("ClientNode", port, "Client", "ReconnectRoom");

            yield return WaitForTask(host.StartHostAndCreateRoomAsync());
            yield return WaitForTask(client.ConnectAndQuickJoinAsync());
            yield return WaitUntil(() => client.Protocol.ClientRoom.Players.Count == 2);

            host.Protocol.RequestStartLoading();
            yield return WaitUntil(() => client.Protocol.ClientRoom.State == RoomState.Loading);
            host.Protocol.NotifyClientLoaded();
            client.Protocol.NotifyClientLoaded();
            yield return WaitUntil(() =>
                client.Protocol.ClientRoom.State == RoomState.InGame &&
                client.ClientUnitViews.Count == 2);

            // Disconnect client while InGame and verify local cleanup
            yield return WaitForTask(client.ShutdownSessionAsync());
            Assert.AreEqual(SessionConnectionState.Disconnected, client.Session.ConnectionState);
            Assert.IsFalse(client.Protocol.ClientRoom.IsInRoom);
            Assert.AreEqual(0, client.ClientUnitViews.Count);
            Assert.AreEqual(0, client.ClientPositions.Count);

            // Return host room to Lobby so the same client can reconnect
            Assert.IsTrue(host.Session.Rooms.TryGetRoom(host.Protocol.ClientRoom.RoomId, out IRoomInstance hostRoom));
            Assert.IsTrue(hostRoom.EndGame());
            Assert.IsTrue(hostRoom.ReturnToLobby());
            yield return WaitUntil(() => host.Protocol.ClientRoom.State == RoomState.Lobby);
            yield return null;
            yield return null;

            Task<LobbyOperationResult> rejoinTask = client.ConnectAndQuickJoinAsync();
            yield return WaitForTask(rejoinTask);
            Assert.IsTrue(rejoinTask.Result.Success, rejoinTask.Result.ErrorMessage);
            yield return WaitUntil(() =>
                host.Protocol.ClientRoom.Players.Count == 2 &&
                client.Protocol.ClientRoom.Players.Count == 2);

            yield return WaitForTask(client.ShutdownSessionAsync());
            yield return WaitForTask(host.ShutdownSessionAsync());
        }

        /// <summary>
        /// Verifies that joining a full room fails cleanly without disrupting active room members.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_FullRoom_RejectsAdditionalClientWithoutAffectingRoom()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost host = SpawnSandboxNode("HostNode", port, "Host", "SmallRoom");
            host.Configure("127.0.0.1", port, "Host", "SmallRoom", maxPlayers: 2);

            NetSessionSandboxHost client1 = SpawnSandboxNode("Client1", port, "C1", "SmallRoom");
            NetSessionSandboxHost client2 = SpawnSandboxNode("Client2", port, "C2", "SmallRoom");

            yield return WaitForTask(host.StartHostAndCreateRoomAsync());
            Task<LobbyOperationResult> join1 = client1.ConnectAndQuickJoinAsync();
            yield return WaitForTask(join1);
            Assert.IsTrue(join1.Result.Success);
            yield return WaitUntil(() => host.Protocol.ClientRoom.Players.Count == 2);

            Task<LobbyOperationResult> join2 = client2.ConnectAndQuickJoinAsync();
            yield return WaitForTask(join2);
            Assert.IsFalse(join2.Result.Success);
            Assert.IsFalse(client2.Protocol.ClientRoom.IsInRoom);

            Assert.AreEqual(2, host.Protocol.ClientRoom.Players.Count);
            Assert.AreEqual(2, client1.Protocol.ClientRoom.Players.Count);
            Assert.AreEqual(RoomState.Lobby, host.Protocol.ClientRoom.State);

            yield return WaitForTask(client2.ShutdownSessionAsync());
            yield return WaitForTask(client1.ShutdownSessionAsync());
            yield return WaitForTask(host.ShutdownSessionAsync());
        }

        /// <summary>
        /// Verifies that public async wrapper methods update DiscoveredRooms and StatusLog accurately.
        /// </summary>
        [UnityTest]
        public IEnumerator SandboxHost_PublicAsyncWrappers_UpdateDiscoveredRoomsAndStatusLog()
        {
            ushort port = AllocatePort();
            NetSessionSandboxHost server = SpawnSandboxNode("DedicatedServer", port, "Server", "GuiRoom");
            NetSessionSandboxHost client = SpawnSandboxNode("ClientNode", port, "GuiClient", "GuiRoom");

            Assert.IsTrue(server.StartDedicatedServer());
            IRoomInstance serverRoom = server.ServerCreateLobbyRoom();

            Assert.IsTrue(client.ConnectClientOnly());
            yield return WaitUntil(() => client.Session.ConnectionState == SessionConnectionState.Connected);

            Task<IReadOnlyList<RoomSummary>> refreshTask = client.RefreshRoomsAsync();
            yield return WaitForTask(refreshTask);
            Assert.AreEqual(1, client.DiscoveredRooms.Count);
            Assert.AreEqual("Found 1 room(s)", client.StatusLog);

            Task<LobbyOperationResult> joinTask = client.JoinSpecificRoomAsync(client.DiscoveredRooms[0]);
            yield return WaitForTask(joinTask);
            Assert.IsTrue(joinTask.Result.Success);
            Assert.AreEqual($"Joined Room #{serverRoom.Id}", client.StatusLog);

            yield return WaitForTask(client.ShutdownSessionAsync());
            Assert.AreEqual("Disconnected", client.StatusLog);

            // Test CreateRoomOnServerAsync from a fresh client
            Assert.IsTrue(client.ConnectClientOnly());
            yield return WaitUntil(() => client.Session.ConnectionState == SessionConnectionState.Connected);

            Task<LobbyOperationResult> createTask = client.CreateRoomOnServerAsync();
            yield return WaitForTask(createTask);
            Assert.IsTrue(createTask.Result.Success);
            Assert.AreEqual($"Created Room #{createTask.Result.RoomId}", client.StatusLog);

            yield return WaitForTask(client.ShutdownSessionAsync());
            yield return WaitForTask(server.ShutdownSessionAsync());
        }

        private struct SandboxRoomMetadataFallback
        {
        }

        private NetSessionSandboxHost SpawnSandboxNode(string name, ushort port, string playerName, string roomName)
        {
            GameObject go = new GameObject(name);
            _spawnedObjects.Add(go);
            go.SetActive(false);

            // Add NetSessionSandboxHost first, then NetworkManager, then UnityTransport so OnDestroy
            // shuts down the session before NetworkManager/UnityTransport dispose native drivers.
            NetSessionSandboxHost host = go.AddComponent<NetSessionSandboxHost>();
            NetworkManager networkManager = go.AddComponent<NetworkManager>();
            UnityTransport transport = go.AddComponent<UnityTransport>();
            networkManager.NetworkConfig = new NetworkConfig
            {
                NetworkTransport = transport,
                EnableSceneManagement = false
            };

            go.SetActive(true);
            host.Configure("127.0.0.1", port, playerName, roomName);
            return host;
        }

        private static ushort AllocatePort()
        {
            return _nextPort++;
        }

        private static bool AreAllSyncedPlayersReady(ClientRoomView view, bool expectedReady)
        {
            if (view.Players.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < view.Players.Count; i++)
            {
                if (view.Players[i].IsLobbyReady != expectedReady)
                {
                    return false;
                }
            }

            return true;
        }

        private static IEnumerator WaitForTask(Task task, float timeoutSeconds = 5f)
        {
            float start = Time.realtimeSinceStartup;
            while (!task.IsCompleted)
            {
                if (Time.realtimeSinceStartup - start > timeoutSeconds)
                {
                    Assert.Fail($"Timed out waiting for async task after {timeoutSeconds:F1}s.");
                }

                yield return null;
            }

            if (task.IsFaulted)
            {
                Assert.Fail($"Task faulted: {task.Exception}");
            }
        }

        private static IEnumerator WaitUntil(Func<bool> predicate, float timeoutSeconds = 5f)
        {
            float start = Time.realtimeSinceStartup;
            while (!predicate())
            {
                if (Time.realtimeSinceStartup - start > timeoutSeconds)
                {
                    Assert.Fail($"Timed out waiting for condition after {timeoutSeconds:F1}s.");
                }

                yield return null;
            }
        }
    }
}