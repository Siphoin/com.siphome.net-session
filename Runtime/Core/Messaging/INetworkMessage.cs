namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Contract for strongly-typed binary messages (prefer <see langword="struct"/> implementations for zero-GC dispatch).
    /// </summary>
    public interface INetworkMessage
    {
        /// <summary>
        /// Serializes this message's payload into <paramref name="writer"/>.
        /// </summary>
        /// <param name="writer">Target packet writer.</param>
        void Serialize(IPacketWriter writer);

        /// <summary>
        /// Deserializes this message's payload from <paramref name="reader"/>.
        /// </summary>
        /// <param name="reader">Source packet reader.</param>
        void Deserialize(IPacketReader reader);
    }
}