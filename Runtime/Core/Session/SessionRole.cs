namespace Siphome.NetSession.Core.Session
{
    /// <summary>
    /// Active network role of a session instance.
    /// </summary>
    public enum SessionRole
    {
        /// <summary>
        /// Session is inactive or disconnected.
        /// </summary>
        None = 0,

        /// <summary>
        /// Pure remote client connected to a host or dedicated server.
        /// </summary>
        Client = 1,

        /// <summary>
        /// Combined server and local player client.
        /// </summary>
        Host = 2,

        /// <summary>
        /// Headless authoritative server hosting one or more independent rooms.
        /// </summary>
        DedicatedServer = 3
    }
}