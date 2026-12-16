using System;
using System.Collections.Generic;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Instance-based, zero-allocation binary message bus routing packets between <see cref="IPacketTransport"/> and typed handlers.
    /// </summary>
    public sealed class NetworkMessageBus : INetworkMessageBus, IDisposable
    {
        private interface IMessageSlot
        {
            void DispatchClient(IPacketReader reader);
            void DispatchServer(PlayerId senderId, IRoomService roomService, IPacketReader reader);
        }

        private sealed class MessageSlot<T> : IMessageSlot where T : INetworkMessage, new()
        {
            private readonly List<ClientMessageHandler<T>> _clientHandlers = new List<ClientMessageHandler<T>>(2);
            private readonly List<ServerSessionMessageHandler<T>> _serverSessionHandlers = new List<ServerSessionMessageHandler<T>>(2);
            private readonly List<ServerRoomMessageHandler<T>> _serverRoomHandlers = new List<ServerRoomMessageHandler<T>>(2);

            public void AddClient(ClientMessageHandler<T> handler)
            {
                if (!_clientHandlers.Contains(handler))
                {
                    _clientHandlers.Add(handler);
                }
            }

            public void RemoveClient(ClientMessageHandler<T> handler)
            {
                _clientHandlers.Remove(handler);
            }

            public void AddServerSession(ServerSessionMessageHandler<T> handler)
            {
                if (!_serverSessionHandlers.Contains(handler))
                {
                    _serverSessionHandlers.Add(handler);
                }
            }

            public void RemoveServerSession(ServerSessionMessageHandler<T> handler)
            {
                _serverSessionHandlers.Remove(handler);
            }

            public void AddServerRoom(ServerRoomMessageHandler<T> handler)
            {
                if (!_serverRoomHandlers.Contains(handler))
                {
                    _serverRoomHandlers.Add(handler);
                }
            }

            public void RemoveServerRoom(ServerRoomMessageHandler<T> handler)
            {
                _serverRoomHandlers.Remove(handler);
            }

            public void DispatchClient(IPacketReader reader)
            {
                if (_clientHandlers.Count == 0)
                {
                    return;
                }

                T message = new T();
                message.Deserialize(reader);

                for (int i = 0; i < _clientHandlers.Count; i++)
                {
                    _clientHandlers[i](in message);
                }
            }

            public void DispatchServer(PlayerId senderId, IRoomService roomService, IPacketReader reader)
            {
                bool hasSession = _serverSessionHandlers.Count > 0;
                IRoomInstance senderRoom = null;
                bool hasRoom = _serverRoomHandlers.Count > 0
                    && roomService != null
                    && roomService.TryGetRoomForPlayer(senderId, out senderRoom);

                if (!hasSession && !hasRoom)
                {
                    return;
                }

                T message = new T();
                message.Deserialize(reader);

                if (hasSession)
                {
                    for (int i = 0; i < _serverSessionHandlers.Count; i++)
                    {
                        _serverSessionHandlers[i](senderId, in message);
                    }
                }

                if (hasRoom)
                {
                    for (int i = 0; i < _serverRoomHandlers.Count; i++)
                    {
                        _serverRoomHandlers[i](senderRoom, senderId, in message);
                    }
                }
            }
        }

        private readonly IPacketTransport _transport;
        private readonly IRoomService _roomService;
        private readonly Dictionary<uint, IMessageSlot> _slotsById;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new <see cref="NetworkMessageBus"/> bound to <paramref name="transport"/> and <paramref name="roomService"/>.
        /// </summary>
        /// <param name="transport">Underlying binary packet transport.</param>
        /// <param name="roomService">Room router used to resolve sender rooms on server-side room handlers.</param>
        /// <param name="registry">Optional pre-populated message registry.</param>
        public NetworkMessageBus(IPacketTransport transport, IRoomService roomService, MessageRegistry registry = null)
        {
            _transport = transport ?? throw new ArgumentNullException(nameof(transport));
            _roomService = roomService;
            Registry = registry ?? new MessageRegistry();
            _slotsById = new Dictionary<uint, IMessageSlot>(32);

            _transport.OnClientPacketReceived += HandleClientPacketReceived;
            _transport.OnServerPacketReceived += HandleServerPacketReceived;
        }

        /// <inheritdoc />
        public MessageRegistry Registry { get; }

        /// <inheritdoc />
        public void SendToServer<T>(in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced)
            where T : INetworkMessage, new()
        {
            uint messageId = ResolveMessageIdOrThrow<T>();
            IPacketWriter writer = _transport.BeginWrite(messageId);
            message.Serialize(writer);
            _transport.EndWriteToServer(delivery);
        }

        /// <inheritdoc />
        public void SendToPlayer<T>(PlayerId targetPlayerId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced)
            where T : INetworkMessage, new()
        {
            if (!targetPlayerId.IsValid)
            {
                throw new ArgumentException("Target player identifier must be valid.", nameof(targetPlayerId));
            }

            uint messageId = ResolveMessageIdOrThrow<T>();
            IPacketWriter writer = _transport.BeginWrite(messageId);
            message.Serialize(writer);
            _transport.EndWriteToPlayer(targetPlayerId, delivery);
        }

        /// <inheritdoc />
        public void SendToRoom<T>(RoomId roomId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced, PlayerId excludePlayerId = default)
            where T : INetworkMessage, new()
        {
            if (!roomId.IsValid)
            {
                throw new ArgumentException("Room identifier must be valid.", nameof(roomId));
            }

            uint messageId = ResolveMessageIdOrThrow<T>();
            IPacketWriter writer = _transport.BeginWrite(messageId);
            message.Serialize(writer);
            _transport.EndWriteToRoom(roomId, delivery, excludePlayerId);
        }

        /// <inheritdoc />
        public void SubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            GetOrCreateSlot<T>().AddClient(handler);
        }

        /// <inheritdoc />
        public void UnsubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new()
        {
            if (handler != null && TryGetSlot<T>(out MessageSlot<T> slot))
            {
                slot.RemoveClient(handler);
            }
        }

        /// <inheritdoc />
        public void SubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            GetOrCreateSlot<T>().AddServerSession(handler);
        }

        /// <inheritdoc />
        public void UnsubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new()
        {
            if (handler != null && TryGetSlot<T>(out MessageSlot<T> slot))
            {
                slot.RemoveServerSession(handler);
            }
        }

        /// <inheritdoc />
        public void SubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            GetOrCreateSlot<T>().AddServerRoom(handler);
        }

        /// <inheritdoc />
        public void UnsubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new()
        {
            if (handler != null && TryGetSlot<T>(out MessageSlot<T> slot))
            {
                slot.RemoveServerRoom(handler);
            }
        }

        /// <summary>
        /// Detaches transport listeners and clears all registered handler slots.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _transport.OnClientPacketReceived -= HandleClientPacketReceived;
            _transport.OnServerPacketReceived -= HandleServerPacketReceived;
            _slotsById.Clear();
        }

        private uint ResolveMessageIdOrThrow<T>() where T : INetworkMessage, new()
        {
            if (!Registry.TryGetMessageId<T>(out uint messageId))
            {
                throw new InvalidOperationException($"Message type {typeof(T).FullName} is not registered in MessageRegistry.");
            }

            return messageId;
        }

        private MessageSlot<T> GetOrCreateSlot<T>() where T : INetworkMessage, new()
        {
            uint messageId = Registry.Register<T>();
            if (_slotsById.TryGetValue(messageId, out IMessageSlot existing))
            {
                return (MessageSlot<T>)existing;
            }

            MessageSlot<T> created = new MessageSlot<T>();
            _slotsById.Add(messageId, created);
            return created;
        }

        private bool TryGetSlot<T>(out MessageSlot<T> slot) where T : INetworkMessage, new()
        {
            if (Registry.TryGetMessageId<T>(out uint messageId)
                && _slotsById.TryGetValue(messageId, out IMessageSlot existing))
            {
                slot = (MessageSlot<T>)existing;
                return true;
            }

            slot = null;
            return false;
        }

        private void HandleClientPacketReceived(uint messageId, IPacketReader reader)
        {
            if (!_isDisposed && _slotsById.TryGetValue(messageId, out IMessageSlot slot))
            {
                slot.DispatchClient(reader);
            }
        }

        private void HandleServerPacketReceived(PlayerId senderId, uint messageId, IPacketReader reader)
        {
            if (!_isDisposed && _slotsById.TryGetValue(messageId, out IMessageSlot slot))
            {
                slot.DispatchServer(senderId, _roomService, reader);
            }
        }
    }
}