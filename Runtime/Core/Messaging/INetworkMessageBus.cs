using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Delegate invoked on a client when a typed message arrives from the server.
    /// </summary>
    /// <typeparam name="T">Message type.</typeparam>
    /// <param name="message">Deserialized message payload.</param>
    public delegate void ClientMessageHandler<T>(in T message) where T : INetworkMessage, new();

    /// <summary>
    /// Delegate invoked on the server for session-level messages not scoped to a specific room.
    /// </summary>
    /// <typeparam name="T">Message type.</typeparam>
    /// <param name="senderId">Originating client identifier.</param>
    /// <param name="message">Deserialized message payload.</param>
    public delegate void ServerSessionMessageHandler<T>(PlayerId senderId, in T message) where T : INetworkMessage, new();

    /// <summary>
    /// Delegate invoked on the server for room-scoped messages routed to the sender's current room.
    /// </summary>
    /// <typeparam name="T">Message type.</typeparam>
    /// <param name="room">Room currently occupied by <paramref name="senderId"/>.</param>
    /// <param name="senderId">Originating client identifier.</param>
    /// <param name="message">Deserialized message payload.</param>
    public delegate void ServerRoomMessageHandler<T>(IRoomInstance room, PlayerId senderId, in T message) where T : INetworkMessage, new();

    /// <summary>
    /// Strongly-typed, zero-allocation binary message bus for Client-to-Server commands and Server-to-Client snapshots.
    /// </summary>
    public interface INetworkMessageBus
    {
        /// <summary>
        /// Gets the message type registry used by this bus.
        /// </summary>
        MessageRegistry Registry { get; }

        /// <summary>
        /// Sends a typed message from the local client to the server.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="message">Message payload.</param>
        /// <param name="delivery">Transport delivery guarantee.</param>
        void SendToServer<T>(in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced)
            where T : INetworkMessage, new();

        /// <summary>
        /// Sends a typed message from the server to a specific player.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="targetPlayerId">Destination player identifier.</param>
        /// <param name="message">Message payload.</param>
        /// <param name="delivery">Transport delivery guarantee.</param>
        void SendToPlayer<T>(PlayerId targetPlayerId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced)
            where T : INetworkMessage, new();

        /// <summary>
        /// Broadcasts a typed message from the server only to players inside <paramref name="roomId"/>.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="roomId">Target room identifier.</param>
        /// <param name="message">Message payload.</param>
        /// <param name="delivery">Transport delivery guarantee.</param>
        /// <param name="excludePlayerId">Optional player identifier to exclude from the broadcast.</param>
        void SendToRoom<T>(RoomId roomId, in T message, PacketDelivery delivery = PacketDelivery.ReliableSequenced, PlayerId excludePlayerId = default)
            where T : INetworkMessage, new();

        /// <summary>
        /// Subscribes a client-side handler for <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="handler">Callback invoked on arrival.</param>
        void SubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new();

        /// <summary>
        /// Unsubscribes a client-side handler for <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="handler">Previously registered callback.</param>
        void UnsubscribeClient<T>(ClientMessageHandler<T> handler) where T : INetworkMessage, new();

        /// <summary>
        /// Subscribes a server-side session-level handler for <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="handler">Callback invoked on arrival.</param>
        void SubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new();

        /// <summary>
        /// Unsubscribes a server-side session-level handler for <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="handler">Previously registered callback.</param>
        void UnsubscribeServerSession<T>(ServerSessionMessageHandler<T> handler) where T : INetworkMessage, new();

        /// <summary>
        /// Subscribes a server-side room-routed handler for <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="handler">Callback invoked only when the sender belongs to an active room.</param>
        void SubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new();

        /// <summary>
        /// Unsubscribes a server-side room-routed handler for <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="handler">Previously registered callback.</param>
        void UnsubscribeServerRoom<T>(ServerRoomMessageHandler<T> handler) where T : INetworkMessage, new();
    }
}