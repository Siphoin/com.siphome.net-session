using System;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;
using Siphome.NetSession.Core.Session;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

namespace Siphome.NetSession.NgoAdapter
{
    /// <summary>
    /// NGO-backed implementation of <see cref="INetworkSession"/> using <see cref="NetworkManager"/> purely for
    /// connections and binary messaging, keeping scene management disabled for multi-room isolation.
    /// </summary>
    public sealed class NgoNetworkSession : INetworkSession
    {
        
        private readonly NetworkManager _networkManager;
        private readonly RoomManager _roomManager;
        private readonly NgoPacketTransport _packetTransport;
        private readonly NetworkMessageBus _messageBus;
        private readonly NetworkPingMonitor _pingMonitor;
        private bool _isDisposed;
        /// <inheritdoc />
        public int PingMs => _pingMonitor.CurrentPingMs;

        /// <inheritdoc />
        public event Action<int> OnPingUpdated;

        /// <inheritdoc />
        public bool TryGetPingMs(out int pingMs)
        {
            if (Role == SessionRole.Client && ConnectionState == SessionConnectionState.Connected && _pingMonitor.HasValidPing)
            {
                pingMs = _pingMonitor.CurrentPingMs;
                return true;
            }

            pingMs = -1;
            return false;
        }
        /// <summary>
        /// Initializes a new <see cref="NgoNetworkSession"/> bound to a dedicated <see cref="NetworkManager"/> instance.
        /// </summary>
        /// <param name="networkManager">Scene or spawned NGO <see cref="NetworkManager"/>.</param>
        /// <param name="registry">Optional pre-configured <see cref="MessageRegistry"/>.</param>
        public NgoNetworkSession(NetworkManager networkManager, MessageRegistry registry = null)
        {
            _networkManager = networkManager != null ? networkManager : throw new ArgumentNullException(nameof(networkManager));
            _roomManager = new RoomManager();
            _packetTransport = new NgoPacketTransport(_networkManager, _roomManager);
            _messageBus = new NetworkMessageBus(_packetTransport, _roomManager, registry);
            _pingMonitor = new NetworkPingMonitor(_messageBus);
            _pingMonitor.OnPingUpdated += HandlePingUpdated;

            // Disable NGO global scene sync so independent rooms manage their own local scenes/worlds.
            if (_networkManager.NetworkConfig != null)
            {
                _networkManager.NetworkConfig.EnableSceneManagement = false;
            }

            SubscribeNetworkCallbacks();
        }

        /// <inheritdoc />
        public SessionRole Role { get; private set; }

        /// <inheritdoc />
        public SessionConnectionState ConnectionState { get; private set; }

        /// <inheritdoc />
        public PlayerId LocalPlayerId
        {
            get
            {
                if (_networkManager == null || !_networkManager.IsListening || !_networkManager.IsClient)
                {
                    return PlayerId.Invalid;
                }

                return PlayerId.FromClientId(_networkManager.LocalClientId);
            }
        }

        /// <inheritdoc />
        public IRoomService Rooms => _roomManager;

        /// <inheritdoc />
        public INetworkMessageBus MessageBus => _messageBus;

        /// <inheritdoc />
        public event Action<SessionConnectionState, SessionConnectionState> OnConnectionStateChanged;

        /// <inheritdoc />
        public event Action<PlayerId> OnClientConnected;

        /// <inheritdoc />
        public event Action<PlayerId> OnClientDisconnected;

        /// <inheritdoc />
        public bool StartHost(SessionHostConfig config)
        {
            if (_isDisposed || _networkManager == null || _networkManager.IsListening)
            {
                return false;
            }

            SessionHostConfig effective = config ?? new SessionHostConfig();
            ConfigureTransport("127.0.0.1", effective.Port, effective.BindAddress);

            Role = SessionRole.Host;
            SetConnectionState(SessionConnectionState.Connecting);

            if (!_networkManager.StartHost())
            {
                Role = SessionRole.None;
                SetConnectionState(SessionConnectionState.Disconnected);
                return false;
            }

            _packetTransport.Attach();
            SetConnectionState(SessionConnectionState.Connected);
            return true;
        }

        /// <inheritdoc />
        public bool StartServer(SessionServerConfig config)
        {
            if (_isDisposed || _networkManager == null || _networkManager.IsListening)
            {
                return false;
            }

            SessionServerConfig effective = config ?? new SessionServerConfig();
            ConfigureTransport("127.0.0.1", effective.Port, effective.BindAddress);

            Role = SessionRole.DedicatedServer;
            SetConnectionState(SessionConnectionState.Connecting);

            if (!_networkManager.StartServer())
            {
                Role = SessionRole.None;
                SetConnectionState(SessionConnectionState.Disconnected);
                return false;
            }

            _packetTransport.Attach();
            SetConnectionState(SessionConnectionState.Connected);
            return true;
        }

        /// <inheritdoc />
        public bool StartClient(SessionClientConfig config)
        {
            if (_isDisposed || _networkManager == null || _networkManager.IsListening)
            {
                return false;
            }

            SessionClientConfig effective = config ?? new SessionClientConfig();
            ConfigureTransport(effective.Address, effective.Port, null);

            Role = SessionRole.Client;
            SetConnectionState(SessionConnectionState.Connecting);

            if (!_networkManager.StartClient())
            {
                Role = SessionRole.None;
                SetConnectionState(SessionConnectionState.Disconnected);
                return false;
            }

            _packetTransport.Attach();
            return true;
        }

        /// <inheritdoc />
        public void Shutdown()
        {
            if (ConnectionState == SessionConnectionState.Disconnected && Role == SessionRole.None)
            {
                return;
            }

            SetConnectionState(SessionConnectionState.Disconnecting);
            _packetTransport.Detach();

            if (_networkManager != null && _networkManager.IsListening)
            {
                _networkManager.Shutdown();
            }

            ClearAllRooms();
            Role = SessionRole.None;
            SetConnectionState(SessionConnectionState.Disconnected);
        }

        /// <inheritdoc />
        public void Tick(float deltaTime)
        {
            if (_isDisposed)
            {
                return;
            }

            _roomManager.TickAll(deltaTime);
            _pingMonitor.Tick(deltaTime, Role == SessionRole.Client && ConnectionState == SessionConnectionState.Connected);
        }

        /// <summary>
        /// Shuts down the session, detaches NGO callbacks, and disposes owned resources.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            Shutdown();
            _isDisposed = true;
            UnsubscribeNetworkCallbacks();
            _messageBus.Dispose();
            _packetTransport.Dispose();
            _roomManager.Dispose();
            _pingMonitor.OnPingUpdated -= HandlePingUpdated;
            _pingMonitor.Dispose();
        }

        private void ConfigureTransport(string address, ushort port, string listenAddress)
        {
            if (_networkManager.NetworkConfig == null)
            {
                return;
            }

            if (_networkManager.NetworkConfig.NetworkTransport is UnityTransport utp)
            {
                utp.SetConnectionData(address, port, listenAddress);
            }
        }

        private void SubscribeNetworkCallbacks()
        {
            _networkManager.OnServerStarted += HandleServerStarted;
            _networkManager.OnClientStarted += HandleClientStarted;
            _networkManager.OnClientConnectedCallback += HandleClientConnected;
            _networkManager.OnClientDisconnectCallback += HandleClientDisconnected;
            _networkManager.OnServerStopped += HandleTransportStopped;
            _networkManager.OnClientStopped += HandleTransportStopped;
        }

        private void UnsubscribeNetworkCallbacks()
        {
            if (_networkManager == null)
            {
                return;
            }

            _networkManager.OnServerStarted -= HandleServerStarted;
            _networkManager.OnClientStarted -= HandleClientStarted;
            _networkManager.OnClientConnectedCallback -= HandleClientConnected;
            _networkManager.OnClientDisconnectCallback -= HandleClientDisconnected;
            _networkManager.OnServerStopped -= HandleTransportStopped;
            _networkManager.OnClientStopped -= HandleTransportStopped;
        }

        private void HandleServerStarted()
        {
            _packetTransport.Attach();
            SetConnectionState(SessionConnectionState.Connected);
        }

        private void HandleClientStarted()
        {
            _packetTransport.Attach();
        }

        private void HandleClientConnected(ulong clientId)
        {
            PlayerId playerId = PlayerId.FromClientId(clientId);

            if (Role == SessionRole.Client && clientId == _networkManager.LocalClientId)
            {
                SetConnectionState(SessionConnectionState.Connected);
            }

            OnClientConnected?.Invoke(playerId);
        }

        private void HandleClientDisconnected(ulong clientId)
        {
            PlayerId playerId = PlayerId.FromClientId(clientId);

            if (_networkManager.IsServer)
            {
                _roomManager.TryLeaveRoom(playerId, out _);
            }

            OnClientDisconnected?.Invoke(playerId);

            if (Role == SessionRole.Client && clientId == _networkManager.LocalClientId)
            {
                _packetTransport.Detach();
                Role = SessionRole.None;
                SetConnectionState(SessionConnectionState.Disconnected);
            }
        }

        private void HandleTransportStopped(bool _)
        {
            if (_networkManager != null && _networkManager.IsListening)
            {
                return;
            }

            _packetTransport.Detach();
            ClearAllRooms();
            Role = SessionRole.None;
            SetConnectionState(SessionConnectionState.Disconnected);
        }

        private void ClearAllRooms()
        {
            if (_roomManager.RoomCount == 0)
            {
                return;
            }

            RoomId[] ids = new RoomId[_roomManager.RoomCount];
            int count = _roomManager.GetRoomIds(ids);
            for (int i = 0; i < count; i++)
            {
                _roomManager.DestroyRoom(ids[i]);
            }
        }

        private void SetConnectionState(SessionConnectionState next)
        {
            if (ConnectionState == next)
            {
                return;
            }

            SessionConnectionState previous = ConnectionState;
            ConnectionState = next;
            OnConnectionStateChanged?.Invoke(previous, next);

            if (next == SessionConnectionState.Connected && Role == SessionRole.Client)
            {
                _pingMonitor.SendPingNow();
            }
            else if (next == SessionConnectionState.Disconnected)
            {
                _pingMonitor.Reset();
            }
        }

        private void HandlePingUpdated(int pingMs)
        {
            OnPingUpdated?.Invoke(pingMs);
        }


    }
}