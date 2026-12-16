using System;

namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Low-level packet transport sink bridging <see cref="INetworkMessageBus"/> to NGO or in-memory test loopback.
    /// </summary>
    public interface IPacketTransport
    {
        /// <summary>
        /// Raised on the client when a packet arrives from the server as (messageId, reader).
        /// </summary>
        event Action<uint, IPacketReader> OnClientPacketReceived;

        /// <summary>
        /// Raised on the server when a packet arrives from a client as (senderId, messageId, reader).
        /// </summary>
        event Action<PlayerId, uint, IPacketReader> OnServerPacketReceived;

        /// <summary>
        /// Begins writing an outbound packet, returning a reusable writer already positioned after the <paramref name="messageId"/> header.
        /// </summary>
        /// <param name="messageId">Unique registered message identifier.</param>
        /// <returns>Reusable packet writer.</returns>
        IPacketWriter BeginWrite(uint messageId);

        /// <summary>
        /// Sends the packet prepared via <see cref="BeginWrite"/> from the local client to the server.
        /// </summary>
        /// <param name="delivery">Delivery guarantee.</param>
        void EndWriteToServer(PacketDelivery delivery);

        /// <summary>
        /// Sends the packet prepared via <see cref="BeginWrite"/> from the server to a specific player.
        /// </summary>
        /// <param name="targetPlayerId">Target client identifier.</param>
        /// <param name="delivery">Delivery guarantee.</param>
        void EndWriteToPlayer(PlayerId targetPlayerId, PacketDelivery delivery);

        /// <summary>
        /// Broadcasts the packet prepared via <see cref="BeginWrite"/> from the server to all players in <paramref name="roomId"/>.
        /// </summary>
        /// <param name="roomId">Target room identifier.</param>
        /// <param name="delivery">Delivery guarantee.</param>
        /// <param name="excludePlayerId">Optional player identifier to exclude (or <see cref="PlayerId.Invalid"/> for none).</param>
        void EndWriteToRoom(RoomId roomId, PacketDelivery delivery, PlayerId excludePlayerId = default);
    }
}