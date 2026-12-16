using System;
using System.Collections.Generic;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;
using Unity.Netcode;

namespace Siphome.NetSession.NgoAdapter
{
    /// <summary>
    /// Zero-GC <see cref="IPacketTransport"/> implementation over NGO <see cref="CustomMessagingManager"/> unnamed messages.
    /// </summary>
    public sealed class NgoPacketTransport : IPacketTransport, IDisposable
    {
        private const uint ProtocolMagic = 0x534E5431U; // "SNT1"
        private const int DirectionOffset = 4;
        private const int HeaderSize = 9; // Magic (4) + Direction (1) + MessageId (4)
        private const byte DirectionClientToServer = 0;
        private const byte DirectionServerToClient = 1;

        private readonly NetworkManager _networkManager;
        private readonly IRoomService _roomService;
        private readonly NgoPacketWriter _writer;
        private readonly NgoPacketReader _reader;
        private readonly List<ulong> _recipientIds;
        private PlayerId[] _roomPlayerScratch;
        private bool _isAttached;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new <see cref="NgoPacketTransport"/> bound to a specific <see cref="NetworkManager"/> and <see cref="IRoomService"/>.
        /// </summary>
        /// <param name="networkManager">Target NGO manager instance.</param>
        /// <param name="roomService">Room service used to resolve room member client IDs for room-scoped broadcasts.</param>
        public NgoPacketTransport(NetworkManager networkManager, IRoomService roomService)
        {
            _networkManager = networkManager != null ? networkManager : throw new ArgumentNullException(nameof(networkManager));
            _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
            _writer = new NgoPacketWriter();
            _reader = new NgoPacketReader();
            _recipientIds = new List<ulong>(32);
            _roomPlayerScratch = new PlayerId[32];
        }

        /// <inheritdoc />
        public event Action<uint, IPacketReader> OnClientPacketReceived;

        /// <inheritdoc />
        public event Action<PlayerId, uint, IPacketReader> OnServerPacketReceived;

        /// <summary>
        /// Subscribes to <see cref="CustomMessagingManager.OnUnnamedMessage"/> once NGO has initialized messaging.
        /// </summary>
        public void Attach()
        {
            if (_isDisposed || _isAttached)
            {
                return;
            }

            if (_networkManager == null || _networkManager.CustomMessagingManager == null)
            {
                return;
            }

            _networkManager.CustomMessagingManager.OnUnnamedMessage += HandleUnnamedMessage;
            _isAttached = true;
        }

        /// <summary>
        /// Unsubscribes from <see cref="CustomMessagingManager.OnUnnamedMessage"/>.
        /// </summary>
        public void Detach()
        {
            if (!_isAttached)
            {
                return;
            }

            if (_networkManager != null && _networkManager.CustomMessagingManager != null)
            {
                _networkManager.CustomMessagingManager.OnUnnamedMessage -= HandleUnnamedMessage;
            }

            _isAttached = false;
        }

        /// <inheritdoc />
        public IPacketWriter BeginWrite(uint messageId)
        {
            _writer.Reset();
            _writer.WriteUInt32(ProtocolMagic);
            _writer.WriteByte(DirectionClientToServer);
            _writer.WriteUInt32(messageId);
            return _writer;
        }

        /// <inheritdoc />
        public void EndWriteToServer(PacketDelivery delivery)
        {
            if (!CanSend() || !_networkManager.IsClient)
            {
                return;
            }

            _writer.PatchByteAt(DirectionOffset, DirectionClientToServer);
            _networkManager.CustomMessagingManager.SendUnnamedMessage(
                NetworkManager.ServerClientId,
                _writer.Buffer,
                MapDelivery(delivery));
        }

        /// <inheritdoc />
        public void EndWriteToPlayer(PlayerId targetPlayerId, PacketDelivery delivery)
        {
            if (!CanSend() || !_networkManager.IsServer || !targetPlayerId.TryGetValue(out ulong clientId))
            {
                return;
            }

            _writer.PatchByteAt(DirectionOffset, DirectionServerToClient);
            _networkManager.CustomMessagingManager.SendUnnamedMessage(
                clientId,
                _writer.Buffer,
                MapDelivery(delivery));
        }

        /// <inheritdoc />
        public void EndWriteToRoom(RoomId roomId, PacketDelivery delivery, PlayerId excludePlayerId = default)
        {
            if (!CanSend() || !_networkManager.IsServer)
            {
                return;
            }

            if (!_roomService.TryGetRoom(roomId, out IRoomInstance room) || room.PlayerCount == 0)
            {
                return;
            }

            if (_roomPlayerScratch.Length < room.PlayerCount)
            {
                _roomPlayerScratch = new PlayerId[room.PlayerCount];
            }

            int count = room.GetPlayerIds(_roomPlayerScratch);
            _recipientIds.Clear();

            for (int i = 0; i < count; i++)
            {
                PlayerId pid = _roomPlayerScratch[i];
                if (excludePlayerId.IsValid && pid == excludePlayerId)
                {
                    continue;
                }

                if (pid.TryGetValue(out ulong rawClientId))
                {
                    _recipientIds.Add(rawClientId);
                }
            }

            if (_recipientIds.Count == 0)
            {
                return;
            }

            _writer.PatchByteAt(DirectionOffset, DirectionServerToClient);
            _networkManager.CustomMessagingManager.SendUnnamedMessage(
                _recipientIds,
                _writer.Buffer,
                MapDelivery(delivery));
        }

        /// <summary>
        /// Detaches from NGO messaging and frees the native write buffer.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            Detach();
            _writer.Dispose();
        }

        private bool CanSend()
        {
            return !_isDisposed
                && _networkManager != null
                && _networkManager.IsListening
                && _networkManager.CustomMessagingManager != null;
        }

        private void HandleUnnamedMessage(ulong senderClientId, FastBufferReader reader)
        {
            if (_isDisposed || reader.Length < HeaderSize)
            {
                return;
            }

            _reader.Bind(reader);
            uint magic = _reader.ReadUInt32();
            if (magic != ProtocolMagic)
            {
                return;
            }

            byte direction = _reader.ReadByte();
            uint messageId = _reader.ReadUInt32();

            if (direction == DirectionClientToServer)
            {
                if (_networkManager.IsServer)
                {
                    OnServerPacketReceived?.Invoke(PlayerId.FromClientId(senderClientId), messageId, _reader);
                }

                return;
            }

            if (direction == DirectionServerToClient)
            {
                if (_networkManager.IsClient && senderClientId == NetworkManager.ServerClientId)
                {
                    OnClientPacketReceived?.Invoke(messageId, _reader);
                }
            }
        }

        private static NetworkDelivery MapDelivery(PacketDelivery delivery)
        {
            switch (delivery)
            {
                case PacketDelivery.Unreliable:
                    return NetworkDelivery.Unreliable;
                case PacketDelivery.UnreliableSequenced:
                    return NetworkDelivery.UnreliableSequenced;
                case PacketDelivery.Reliable:
                    return NetworkDelivery.Reliable;
                default:
                    return NetworkDelivery.ReliableSequenced;
            }
        }
    }
}