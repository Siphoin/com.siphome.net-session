using System;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Core.Session
{
    /// <summary>
    /// Top-level instance-based network session facade unifying transport role, room routing, and binary messaging.
    /// </summary>
    public interface INetworkSession : IDisposable
    {
        /// <summary>
        /// Gets the active network role of this session.
        /// </summary>
        SessionRole Role { get; }

        /// <summary>
        /// Gets the current connection state.
        /// </summary>
        SessionConnectionState ConnectionState { get; }

        /// <summary>
        /// Gets the local client's <see cref="PlayerId"/>, or <see cref="PlayerId.Invalid"/> on a headless server or when disconnected.
        /// </summary>
        PlayerId LocalPlayerId { get; }

        /// <summary>
        /// Gets the multi-room service managing rooms and player-to-room routing.
        /// </summary>
        IRoomService Rooms { get; }

        /// <summary>
        /// Gets the typed zero-allocation binary message bus.
        /// </summary>
        INetworkMessageBus MessageBus { get; }

        /// <summary>
        /// Gets the smoothed round-trip ping to the server in milliseconds for connected clients, or -1 if unavailable.
        /// </summary>
        int PingMs { get; }

        /// <summary>
        /// Raised when the measured client <see cref="PingMs"/> changes.
        /// </summary>
        event Action<int> OnPingUpdated;

        /// <summary>
        /// Attempts to retrieve the current client-to-server ping in milliseconds.
        /// </summary>
        /// <param name="pingMs">Outputs the ping in milliseconds when available.</param>
        /// <returns>True when running as a connected client with a measured RTT sample.</returns>
        bool TryGetPingMs(out int pingMs);

        /// <summary>
        /// Raised whenever <see cref="ConnectionState"/> changes as (previousState, newState).
        /// </summary>
        event Action<SessionConnectionState, SessionConnectionState> OnConnectionStateChanged;

        /// <summary>
        /// Raised on Host/Server when a remote or local transport client connects.
        /// </summary>
        event Action<PlayerId> OnClientConnected;

        /// <summary>
        /// Raised on Host/Server when a transport client disconnects.
        /// </summary>
        event Action<PlayerId> OnClientDisconnected;

        /// <summary>
        /// Starts a combined Host session (authoritative server + local client).
        /// </summary>
        /// <param name="config">Host configuration.</param>
        /// <returns>True if startup succeeded.</returns>
        bool StartHost(SessionHostConfig config);

        /// <summary>
        /// Starts a headless Dedicated Server session capable of running N concurrent rooms.
        /// </summary>
        /// <param name="config">Server configuration.</param>
        /// <returns>True if startup succeeded.</returns>
        bool StartServer(SessionServerConfig config);

        /// <summary>
        /// Starts a Client session and initiates connection to a Host or Dedicated Server.
        /// </summary>
        /// <param name="config">Client connection configuration.</param>
        /// <returns>True if connection attempt started.</returns>
        bool StartClient(SessionClientConfig config);

        /// <summary>
        /// Shuts down the active transport session and destroys all local rooms.
        /// </summary>
        void Shutdown();

        /// <summary>
        /// Advances all active rooms and session timers by <paramref name="deltaTime"/> seconds.
        /// </summary>
        /// <param name="deltaTime">Elapsed step in seconds.</param>
        void Tick(float deltaTime);
    }
}