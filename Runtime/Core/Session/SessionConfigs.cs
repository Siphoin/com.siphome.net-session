namespace Siphome.NetSession.Core.Session
{
    /// <summary>
    /// Connection settings for starting a combined Host session.
    /// </summary>
    public sealed class SessionHostConfig
    {
        /// <summary>
        /// Gets or sets the local bind IP address.
        /// </summary>
        public string BindAddress { get; set; } = "0.0.0.0";

        /// <summary>
        /// Gets or sets the UDP listen port.
        /// </summary>
        public ushort Port { get; set; } = 7777;

        /// <summary>
        /// Gets or sets the local host player display name.
        /// </summary>
        public string HostPlayerName { get; set; } = "Host";
    }

    /// <summary>
    /// Connection settings for starting a headless Dedicated Server session.
    /// </summary>
    public sealed class SessionServerConfig
    {
        /// <summary>
        /// Gets or sets the local bind IP address.
        /// </summary>
        public string BindAddress { get; set; } = "0.0.0.0";

        /// <summary>
        /// Gets or sets the UDP listen port.
        /// </summary>
        public ushort Port { get; set; } = 7777;
    }

    /// <summary>
    /// Connection settings for joining a Host or Dedicated Server as a Client.
    /// </summary>
    public sealed class SessionClientConfig
    {
        /// <summary>
        /// Gets or sets the remote server IP address or hostname.
        /// </summary>
        public string Address { get; set; } = "127.0.0.1";

        /// <summary>
        /// Gets or sets the remote server UDP port.
        /// </summary>
        public ushort Port { get; set; } = 7777;

        /// <summary>
        /// Gets or sets the local client player display name.
        /// </summary>
        public string PlayerName { get; set; } = "Player";
    }
}