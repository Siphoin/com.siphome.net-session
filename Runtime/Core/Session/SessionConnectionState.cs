namespace Siphome.NetSession.Core.Session
{
    /// <summary>
    /// High-level transport connection state of an <see cref="INetworkSession"/>.
    /// </summary>
    public enum SessionConnectionState
    {
        /// <summary>
        /// Not connected and not listening.
        /// </summary>
        Disconnected = 0,

        /// <summary>
        /// Transport handshake is currently in progress.
        /// </summary>
        Connecting = 1,

        /// <summary>
        /// Actively connected (client) or listening (host/server).
        /// </summary>
        Connected = 2,

        /// <summary>
        /// Graceful shutdown is in progress.
        /// </summary>
        Disconnecting = 3
    }
}