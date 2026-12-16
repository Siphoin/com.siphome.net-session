using System;
using NUnit.Framework;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Tests
{
    /// <summary>
    /// Unit tests verifying binary message routing, room-scoped broadcasts, and zero-GC hot-path dispatch.
    /// </summary>
    public sealed class NetworkMessageBusTests
    {
        private struct MoveUnitCommand : INetworkMessage
        {
            public int UnitId;
            public float TargetX;
            public float TargetZ;

            public void Serialize(IPacketWriter writer)
            {
                writer.WriteInt32(UnitId);
                writer.WriteSingle(TargetX);
                writer.WriteSingle(TargetZ);
            }

            public void Deserialize(IPacketReader reader)
            {
                UnitId = reader.ReadInt32();
                TargetX = reader.ReadSingle();
                TargetZ = reader.ReadSingle();
            }
        }

        private struct PingMessage : INetworkMessage
        {
            public uint Sequence;

            public void Serialize(IPacketWriter writer)
            {
                writer.WriteUInt32(Sequence);
            }

            public void Deserialize(IPacketReader reader)
            {
                Sequence = reader.ReadUInt32();
            }
        }

        /// <summary>
        /// Verifies that room-scoped server handlers resolve the sender's exact room.
        /// </summary>
        [Test]
        public void SendToServer_RoutesToSendersExactRoom()
        {
            RoomManager roomManager = new RoomManager();
            LoopbackPacketTransport transport = new LoopbackPacketTransport(roomManager);
            NetworkMessageBus bus = new NetworkMessageBus(transport, roomManager);

            IRoomInstance roomA = roomManager.CreateRoom(new RoomConfig("RoomA", 4));
            IRoomInstance roomB = roomManager.CreateRoom(new RoomConfig("RoomB", 4));
            roomA.OpenLobby();
            roomB.OpenLobby();

            PlayerId p1 = PlayerId.FromClientId(1UL);
            PlayerId p2 = PlayerId.FromClientId(2UL);
            roomManager.TryJoinRoom(roomA.Id, new SessionPlayer(p1, "P1"));
            roomManager.TryJoinRoom(roomB.Id, new SessionPlayer(p2, "P2"));

            RoomId receivedRoomId = RoomId.Invalid;
            PlayerId receivedSender = PlayerId.Invalid;
            MoveUnitCommand receivedCmd = default;

            bus.SubscribeServerRoom((IRoomInstance room, PlayerId senderId, in MoveUnitCommand cmd) =>
            {
                receivedRoomId = room.Id;
                receivedSender = senderId;
                receivedCmd = cmd;
            });

            transport.SimulatedLocalSenderId = p2;
            bus.SendToServer(new MoveUnitCommand { UnitId = 77, TargetX = 12.5f, TargetZ = -4.25f });

            Assert.AreEqual(roomB.Id, receivedRoomId);
            Assert.AreEqual(p2, receivedSender);
            Assert.AreEqual(77, receivedCmd.UnitId);
            Assert.AreEqual(12.5f, receivedCmd.TargetX);
            Assert.AreEqual(-4.25f, receivedCmd.TargetZ);

            bus.Dispose();
            roomManager.Dispose();
        }

        /// <summary>
        /// Verifies that session-level server handlers work even when the sender has not joined any room yet.
        /// </summary>
        [Test]
        public void SendToServer_SessionHandlerInvokedWithoutRoomMembership()
        {
            RoomManager roomManager = new RoomManager();
            LoopbackPacketTransport transport = new LoopbackPacketTransport(roomManager);
            NetworkMessageBus bus = new NetworkMessageBus(transport, roomManager);

            PlayerId unassignedClient = PlayerId.FromClientId(99UL);
            transport.SimulatedLocalSenderId = unassignedClient;

            PlayerId sessionSender = PlayerId.Invalid;
            uint receivedSeq = 0U;
            int roomCalls = 0;

            bus.SubscribeServerSession((PlayerId senderId, in PingMessage msg) =>
            {
                sessionSender = senderId;
                receivedSeq = msg.Sequence;
            });

            bus.SubscribeServerRoom((IRoomInstance room, PlayerId senderId, in PingMessage msg) =>
            {
                roomCalls++;
            });

            bus.SendToServer(new PingMessage { Sequence = 42U });

            Assert.AreEqual(unassignedClient, sessionSender);
            Assert.AreEqual(42U, receivedSeq);
            Assert.AreEqual(0, roomCalls);

            bus.Dispose();
            roomManager.Dispose();
        }

        /// <summary>
        /// Verifies that room broadcasts reach only members of the target room and respect host exclusion.
        /// </summary>
        [Test]
        public void SendToRoom_BroadcastsOnlyToRoomMembers_AndHonorsExcludeHostZero()
        {
            RoomManager roomManager = new RoomManager();
            LoopbackPacketTransport transport = new LoopbackPacketTransport(roomManager);
            NetworkMessageBus bus = new NetworkMessageBus(transport, roomManager);

            IRoomInstance room1 = roomManager.CreateRoom(new RoomConfig("Room1", 4));
            IRoomInstance room2 = roomManager.CreateRoom(new RoomConfig("Room2", 4));
            room1.OpenLobby();
            room2.OpenLobby();

            PlayerId host0 = PlayerId.FromClientId(0UL);
            PlayerId client1 = PlayerId.FromClientId(1UL);
            PlayerId client2 = PlayerId.FromClientId(2UL);

            roomManager.TryJoinRoom(room1.Id, new SessionPlayer(host0, "Host", isHost: true));
            roomManager.TryJoinRoom(room1.Id, new SessionPlayer(client1, "Client1"));
            roomManager.TryJoinRoom(room2.Id, new SessionPlayer(client2, "Client2"));

            int clientCallbacks = 0;
            bus.SubscribeClient((in PingMessage msg) =>
            {
                if (msg.Sequence == 99U)
                {
                    clientCallbacks++;
                }
            });

            transport.ClearRecordedRecipients();
            bus.SendToRoom(room1.Id, new PingMessage { Sequence = 99U }, PacketDelivery.Unreliable, excludePlayerId: host0);

            Assert.AreEqual(1, clientCallbacks);
            Assert.AreEqual(1, transport.DeliveredRecipients.Count);
            Assert.AreEqual(client1, transport.DeliveredRecipients[0]);

            bus.Dispose();
            roomManager.Dispose();
        }

        /// <summary>
        /// Verifies zero managed heap allocations during repeated struct message serialization and dispatch.
        /// </summary>
        [Test]
        public void HotPath_StructMessagingAllocatesZeroManagedBytesAfterWarmup()
        {
            RoomManager roomManager = new RoomManager();
            LoopbackPacketTransport transport = new LoopbackPacketTransport(roomManager);
            NetworkMessageBus bus = new NetworkMessageBus(transport, roomManager);

            IRoomInstance room = roomManager.CreateRoom(new RoomConfig("PerfRoom", 2));
            room.OpenLobby();
            PlayerId sender = PlayerId.FromClientId(5UL);
            roomManager.TryJoinRoom(room.Id, new SessionPlayer(sender, "PerfPlayer"));
            transport.SimulatedLocalSenderId = sender;

            int sum = 0;
            bus.SubscribeServerRoom((IRoomInstance r, PlayerId id, in MoveUnitCommand cmd) =>
            {
                sum += cmd.UnitId;
            });

            MoveUnitCommand command = new MoveUnitCommand { UnitId = 1, TargetX = 1f, TargetZ = 2f };

            // Warmup JIT and internal buffers before measuring allocations.
            bus.SendToServer(in command);

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 100; i++)
            {
                bus.SendToServer(in command);
            }

            long after = GC.GetAllocatedBytesForCurrentThread();

            Assert.AreEqual(101, sum);
            Assert.AreEqual(0L, after - before);

            bus.Dispose();
            roomManager.Dispose();
        }
    }
}