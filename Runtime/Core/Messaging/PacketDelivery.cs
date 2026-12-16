namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Transport delivery guarantees abstracting NGO delivery modes.
    /// </summary>
    public enum PacketDelivery
    {
        /// <summary>
        /// Unreliable, unordered delivery (best for high-frequency state snapshots).
        /// </summary>
        Unreliable = 0,

        /// <summary>
        /// Unreliable delivery dropping stale out-of-order packets.
        /// </summary>
        UnreliableSequenced = 1,

        /// <summary>
        /// Reliable delivery without ordering guarantees.
        /// </summary>
        Reliable = 2,

        /// <summary>
        /// Reliable and strictly ordered delivery (best for commands and lifecycle events).
        /// </summary>
        ReliableSequenced = 3
    }
}