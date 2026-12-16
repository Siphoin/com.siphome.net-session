using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;
using Siphome.NetSession.Core.Session;
using Siphome.NetSession.NgoAdapter;
using Siphome.NetSession.NgoAdapter.Protocol;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using UnityEngine;
using static Unity.Burst.Intrinsics.X86;

namespace Siphome.NetSession.Demo
{
    /// <summary>
    /// Demo sandbox host bridging NGO <see cref="NetworkManager"/> with multi-room isolated simulations
    /// and zero-GC binary command/snapshot messaging without per-entity NetworkObjects.
    /// </summary>
    public sealed class NetSessionSandboxHost : MonoBehaviour
    {
        [SerializeField] private bool _autoStartDedicatedServer = true;
        private struct SandboxMoveCommand : INetworkMessage
        {
            public float TargetX;
            public float TargetZ;

            public void Serialize(IPacketWriter writer)
            {
                writer.WriteSingle(TargetX);
                writer.WriteSingle(TargetZ);
            }

            public void Deserialize(IPacketReader reader)
            {
                TargetX = reader.ReadSingle();
                TargetZ = reader.ReadSingle();
            }


        }

        private struct SandboxUnitSnapshotMsg : INetworkMessage
        {
            public ulong OwnerPlayerIdRaw;
            public float PosX;
            public float PosZ;

            public void Serialize(IPacketWriter writer)
            {
                writer.WriteUInt64(OwnerPlayerIdRaw);
                writer.WriteSingle(PosX);
                writer.WriteSingle(PosZ);
            }

            public void Deserialize(IPacketReader reader)
            {
                OwnerPlayerIdRaw = reader.ReadUInt64();
                PosX = reader.ReadSingle();
                PosZ = reader.ReadSingle();
            }
        }

        private struct SandboxRoomMetadata
        {
            public int MatchSeed;
        }

        private struct SandboxPlayerUnitState
        {
            public float PosX;
            public float PosZ;
            public float TargetX;
            public float TargetZ;
        }

        private sealed class SandboxRoomWorld : IRoomLifecycle, IRoomTickable, IDisposable
        {
            private const float MoveSpeed = 4.5f;
            private const float SnapshotInterval = 0.05f;

            private readonly INetworkMessageBus _bus;
            private readonly Dictionary<PlayerId, SandboxPlayerUnitState> _units = new Dictionary<PlayerId, SandboxPlayerUnitState>(8);
            private readonly List<PlayerId> _playerKeys = new List<PlayerId>(8);
            private IRoomInstance _room;
            private float _snapshotTimer;

            public SandboxRoomWorld(INetworkMessageBus bus)
            {
                _bus = bus;
            }

            public void OnAttached(IRoomInstance room)
            {
                _room = room;
                PlayerId[] ids = new PlayerId[room.PlayerCount];
                int count = room.GetPlayerIds(ids);
                for (int i = 0; i < count; i++)
                {
                    float startX = (i - (count - 1) * 0.5f) * 2.5f;
                    SetTarget(ids[i], startX, 0f, teleport: true);
                }
            }

            public void OnDetached()
            {
                _units.Clear();
                _playerKeys.Clear();
                _room = null;
            }

            public void SetTarget(PlayerId playerId, float targetX, float targetZ, bool teleport = false)
            {
                if (!_units.TryGetValue(playerId, out SandboxPlayerUnitState state))
                {
                    _playerKeys.Add(playerId);
                    state = new SandboxPlayerUnitState
                    {
                        PosX = targetX,
                        PosZ = targetZ,
                        TargetX = targetX,
                        TargetZ = targetZ
                    };
                }
                else if (teleport)
                {
                    state.PosX = targetX;
                    state.PosZ = targetZ;
                    state.TargetX = targetX;
                    state.TargetZ = targetZ;
                }
                else
                {
                    state.TargetX = targetX;
                    state.TargetZ = targetZ;
                }

                _units[playerId] = state;
            }

            public void Tick(float deltaTime)
            {
                if (_room == null)
                {
                    return;
                }

                for (int i = 0; i < _playerKeys.Count; i++)
                {
                    PlayerId pid = _playerKeys[i];
                    SandboxPlayerUnitState state = _units[pid];
                    float dx = state.TargetX - state.PosX;
                    float dz = state.TargetZ - state.PosZ;
                    float distSq = dx * dx + dz * dz;

                    if (distSq > 0.0001f)
                    {
                        float dist = Mathf.Sqrt(distSq);
                        float step = MoveSpeed * deltaTime;
                        if (step >= dist)
                        {
                            state.PosX = state.TargetX;
                            state.PosZ = state.TargetZ;
                        }
                        else
                        {
                            float inv = step / dist;
                            state.PosX += dx * inv;
                            state.PosZ += dz * inv;
                        }

                        _units[pid] = state;
                    }
                }

                _snapshotTimer += deltaTime;
                if (_snapshotTimer >= SnapshotInterval)
                {
                    _snapshotTimer -= SnapshotInterval;
                    BroadcastSnapshots();
                }
            }

            public void Dispose()
            {
                _units.Clear();
                _playerKeys.Clear();
            }

            private void BroadcastSnapshots()
            {
                for (int i = 0; i < _playerKeys.Count; i++)
                {
                    PlayerId pid = _playerKeys[i];
                    if (!pid.TryGetValue(out ulong rawId))
                    {
                        continue;
                    }

                    SandboxPlayerUnitState state = _units[pid];
                    _bus.SendToRoom(
                        _room.Id,
                        new SandboxUnitSnapshotMsg
                        {
                            OwnerPlayerIdRaw = rawId,
                            PosX = state.PosX,
                            PosZ = state.PosZ
                        },
                        PacketDelivery.Unreliable);
                }
            }
        }

        [SerializeField] private NetworkManager _networkManager;
        [SerializeField] private string _connectAddress = "127.0.0.1";
        [SerializeField] private ushort _port = 7777;
        [SerializeField] private string _playerName = "Player";
        [SerializeField] private string _roomName = "Arena";
        [SerializeField] private int _maxPlayers = 4;

        private NgoNetworkSession _session;
        private RoomProtocolController _protocol;
        private LocalDirectLobbyProvider _lobby;
        private readonly Dictionary<ulong, GameObject> _clientUnitViews = new Dictionary<ulong, GameObject>(8);
        private readonly Dictionary<ulong, Vector2> _clientPositions = new Dictionary<ulong, Vector2>(8);
        private readonly Dictionary<RoomId, Action<RoomState, RoomState>> _roomStateCallbacks = new Dictionary<RoomId, Action<RoomState, RoomState>>(8);
        private IReadOnlyList<RoomSummary> _discoveredRooms = Array.Empty<RoomSummary>();
        private string _statusLog = "Idle";

        /// <summary>Gets the active network session instance.</summary>
        public INetworkSession Session => _session;

        /// <summary>Gets the room protocol controller.</summary>
        public RoomProtocolController Protocol => _protocol;

        /// <summary>Gets the direct-IP lobby provider.</summary>
        public ILobbyProvider Lobby => _lobby;

        /// <summary>Gets the latest client-side synchronized planar positions keyed by raw player ID.</summary>
        public IReadOnlyDictionary<ulong, Vector2> ClientPositions => _clientPositions;

        /// <summary>Gets the local visual cube GameObjects spawned on the client keyed by raw player ID.</summary>
        public IReadOnlyDictionary<ulong, GameObject> ClientUnitViews => _clientUnitViews;

        /// <summary>Gets the most recently queried list of server rooms.</summary>
        public IReadOnlyList<RoomSummary> DiscoveredRooms => _discoveredRooms;

        /// <summary>Gets the latest status text shown in the sandbox HUD.</summary>
        public string StatusLog => _statusLog;

        /// <summary>Configures connection parameters before starting a role (useful for tests or UI).</summary>
        /// <param name="address">Server IP address.</param>
        /// <param name="port">UDP port.</param>
        /// <param name="playerName">Player display name.</param>
        /// <param name="roomName">Default room name.</param>
        /// <param name="maxPlayers">Room capacity.</param>
        public void Configure(string address, ushort port, string playerName, string roomName, int maxPlayers = 4)
        {
            _connectAddress = address;
            _port = port;
            _playerName = playerName;
            _roomName = roomName;
            _maxPlayers = maxPlayers;
            _lobby = new LocalDirectLobbyProvider(
                _session,
                _protocol,
                new SessionHostConfig { Port = _port, HostPlayerName = _playerName });
        }

        /// <summary>Starts a Host session, creates an open lobby room, and updates <see cref="StatusLog"/>.</summary>
        public async Task<LobbyOperationResult> StartHostAndCreateRoomAsync()
        {
            LobbyOperationResult result = await _lobby.CreateLobbyAsync(new RoomConfig(_roomName, _maxPlayers));
            _statusLog = result.Success ? $"Hosted Room #{result.RoomId}" : result.ErrorMessage;
            return result;
        }

        /// <summary>Starts a headless multi-room Dedicated Server.</summary>
        public bool StartDedicatedServer()
        {
            bool ok = _session.StartServer(new SessionServerConfig { Port = _port });
            _statusLog = ok ? $"Dedicated Server listening on {_port}" : "Failed to start server";
            return ok;
        }

        /// <summary>Creates an open lobby room directly on the Dedicated Server.</summary>
        public IRoomInstance ServerCreateLobbyRoom()
        {
            IRoomInstance room = _session.Rooms.CreateRoom(new RoomConfig($"{_roomName}_{_session.Rooms.RoomCount + 1}", _maxPlayers));
            room.CustomData.Set(new SandboxRoomMetadata { MatchSeed = (int)room.Id.Value * 100 });
            room.OpenLobby();
            _statusLog = $"Server created Room {room.Id}";
            return room;
        }

        /// <summary>Connects as a client, quick-joins the first open lobby room, and updates <see cref="StatusLog"/>.</summary>
        public async Task<LobbyOperationResult> ConnectAndQuickJoinAsync()
        {
            RoomSummary target = new RoomSummary(RoomId.Invalid, _roomName, 0, _maxPlayers, RoomState.Lobby, _connectAddress, _port);
            LobbyOperationResult result = await _lobby.JoinLobbyAsync(target, _playerName);
            _statusLog = result.Success ? $"Joined Room #{result.RoomId}" : result.ErrorMessage;
            return result;
        }

        /// <summary>Requests creation of a new room on a connected server and updates <see cref="StatusLog"/>.</summary>
        public async Task<LobbyOperationResult> CreateRoomOnServerAsync()
        {
            LobbyOperationResult result = await _protocol.RequestCreateRoomAsync(new RoomConfig(_roomName, _maxPlayers), _playerName);
            _statusLog = result.Success ? $"Created Room #{result.RoomId}" : result.ErrorMessage;
            return result;
        }

        /// <summary>Queries available rooms on a connected server and updates <see cref="DiscoveredRooms"/> and <see cref="StatusLog"/>.</summary>
        public async Task<IReadOnlyList<RoomSummary>> RefreshRoomsAsync()
        {
            _discoveredRooms = await _protocol.RequestQueryRoomsAsync();
            _statusLog = $"Found {_discoveredRooms.Count} room(s)";
            return _discoveredRooms;
        }

        /// <summary>Joins a specific room summary on a connected server and updates <see cref="StatusLog"/>.</summary>
        /// <param name="summary">Target room summary.</param>
        public async Task<LobbyOperationResult> JoinSpecificRoomAsync(RoomSummary summary)
        {
            LobbyOperationResult result = await _protocol.RequestJoinRoomAsync(summary.RoomId, _playerName);
            _statusLog = result.Success ? $"Joined Room #{result.RoomId}" : result.ErrorMessage;
            return result;
        }

        /// <summary>Connects as a pure client without joining a room yet.</summary>
        public bool ConnectClientOnly()
        {
            bool ok = _session.StartClient(new SessionClientConfig
            {
                Address = _connectAddress,
                Port = _port,
                PlayerName = _playerName
            });
            _statusLog = ok ? "Connecting client..." : "Failed to start client";
            return ok;
        }

        /// <summary>Sends a binary move command to the server for the local player's unit.</summary>
        /// <param name="targetX">Target world X.</param>
        /// <param name="targetZ">Target world Z.</param>
        public void SendMoveCommand(float targetX, float targetZ)
        {
            _session.MessageBus.SendToServer(new SandboxMoveCommand
            {
                TargetX = targetX,
                TargetZ = targetZ
            });
        }

        /// <summary>Leaves the current room and shuts down the session.</summary>
        public async Task ShutdownSessionAsync()
        {
            await _lobby.LeaveLobbyAsync();
            _discoveredRooms = Array.Empty<RoomSummary>();
            ClearClientViews();
            _statusLog = "Disconnected";
        }
        private void Start()
        {
            if (!_autoStartDedicatedServer || _session == null)
            {
                return;
            }

            bool isDedicatedBuild = false;
#if UNITY_SERVER
            isDedicatedBuild = true;
#endif
            ServerLaunchConfig launch = ServerLaunchConfig.Parse(
                Environment.GetCommandLineArgs(),
                isDedicatedBuild,
                Application.isBatchMode,
                Application.isEditor);

            if (!launch.ShouldAutoStart)
            {
                return;
            }

            // Cap frame rate on headless server builds to prevent 100% CPU spinning.
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = launch.TickRate;

            _port = launch.Port;
            _roomName = launch.DefaultRoomName;
            _maxPlayers = launch.DefaultMaxPlayers;

            bool started = _session.StartServer(new SessionServerConfig
            {
                BindAddress = launch.BindAddress,
                Port = launch.Port
            });

            if (!started)
            {
                Debug.LogError($"Failed to auto-start Dedicated Server on {launch.BindAddress}:{launch.Port}.");
                return;
            }

            for (int i = 0; i < launch.AutoCreateRooms; i++)
            {
                IRoomInstance room = _session.Rooms.CreateRoom(
                    new RoomConfig($"{launch.DefaultRoomName}_{i + 1}", launch.DefaultMaxPlayers, launch.AllowJoinInProgress));
                room.CustomData.Set(new SandboxRoomMetadata { MatchSeed = (int)room.Id.Value * 100 });
                room.OpenLobby();
            }

            _statusLog = $"Auto-started Dedicated Server on {launch.BindAddress}:{launch.Port} ({launch.AutoCreateRooms} room(s))";
            Debug.Log(_statusLog);
        }
        private void Awake()
        {
            if (_networkManager == null)
            {
                TryGetComponent(out _networkManager);
            }

            if (_networkManager == null)
            {
                Debug.LogError("NetSessionSandboxHost requires a NetworkManager reference or sibling component.");
                enabled = false;
                return;
            }

            _session = new NgoNetworkSession(_networkManager);
            _protocol = new RoomProtocolController(_session);
            _lobby = new LocalDirectLobbyProvider(
                _session,
                _protocol,
                new SessionHostConfig { Port = _port, HostPlayerName = _playerName });

            RegisterSandboxMessages();
            SubscribeSandboxEvents();
        }

        private void Update()
        {
            if (_session != null)
            {
                _session.Tick(Time.deltaTime);
            }
        }



        private void OnApplicationQuit()
        {
            CleanupSession();
        }

        private void OnDestroy()
        {
            CleanupSession();
        }

        private void CleanupSession()
        {
            ClearClientViews();
            UnsubscribeSandboxEvents();

            if (_protocol != null)
            {
                _protocol.Dispose();
                _protocol = null;
            }

            if (_session != null)
            {
                _session.Dispose();
                _session = null;
            }

            _lobby = null;
            _roomStateCallbacks.Clear();
        }
        private void OnGUI()
        {
            if (_session == null)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(16f, 16f, 380f, Screen.height - 32f), GUI.skin.box);
            string header = _session.Role == SessionRole.Client
                            ? $"Role: {_session.Role} | Conn: {_session.ConnectionState} | Ping: {FormatPing(_session)}"
                            : $"Role: {_session.Role} | Conn: {_session.ConnectionState} | LocalId: {_session.LocalPlayerId}";
            GUILayout.Label(header);
            GUILayout.Label($"Status: {_statusLog}");

            GUILayout.BeginHorizontal();
            GUILayout.Label("Name:", GUILayout.Width(45f));
            _playerName = GUILayout.TextField(_playerName, GUILayout.Width(120f));
            GUILayout.Label("Room:", GUILayout.Width(45f));
            _roomName = GUILayout.TextField(_roomName, GUILayout.Width(120f));
            GUILayout.EndHorizontal();

            if (_session.ConnectionState == SessionConnectionState.Disconnected)
            {
                DrawDisconnectedControls();
            }
            else
            {
                DrawConnectedControls();
            }

            GUILayout.EndArea();
        }

        private void DrawDisconnectedControls()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("IP:", GUILayout.Width(25f));
            _connectAddress = GUILayout.TextField(_connectAddress, GUILayout.Width(130f));
            GUILayout.Label("Port:", GUILayout.Width(35f));
            if (ushort.TryParse(GUILayout.TextField(_port.ToString(), GUILayout.Width(60f)), out ushort parsedPort))
            {
                _port = parsedPort;
            }
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Start Host + Create Room"))
            {
                HostAndCreateRoomFromGuiAsync();
            }

            if (GUILayout.Button("Start Dedicated Server (Multi-Room)"))
            {
                StartDedicatedServer();
            }

            if (GUILayout.Button("Connect & Quick-Join Lobby (Direct IP)"))
            {
                ConnectAndQuickJoinFromGuiAsync();
            }

            if (GUILayout.Button("Connect Client Only (Browse Server Rooms)"))
            {
                ConnectClientOnly();
            }
        }

        private void DrawConnectedControls()
        {
            if (_session.Role == SessionRole.DedicatedServer)
            {
                if (GUILayout.Button("Server: Create New Lobby Room"))
                {
                    ServerCreateLobbyRoom();
                }

                GUILayout.Label($"Active Server Rooms: {_session.Rooms.RoomCount}");
                RoomId[] ids = new RoomId[_session.Rooms.RoomCount];
                int count = _session.Rooms.GetRoomIds(ids);
                for (int i = 0; i < count; i++)
                {
                    if (_session.Rooms.TryGetRoom(ids[i], out IRoomInstance r))
                    {
                        GUILayout.BeginHorizontal();
                        GUILayout.Label($"#{r.Id} '{r.Config.Name}' [{r.State}] ({r.PlayerCount}/{r.Config.MaxPlayers})");
                        if (r.State == RoomState.Lobby && r.PlayerCount > 0 && GUILayout.Button("Load", GUILayout.Width(55f)))
                        {
                            r.BeginLoading();
                        }
                        if (r.State == RoomState.InGame && GUILayout.Button("End", GUILayout.Width(55f)))
                        {
                            r.EndGame();
                        }
                        if (r.State == RoomState.PostGame && GUILayout.Button("Lobby", GUILayout.Width(55f)))
                        {
                            r.ReturnToLobby();
                        }
                        GUILayout.EndHorizontal();
                    }
                }
            }
            else
            {
                DrawClientControls();
            }

            if (GUILayout.Button("Disconnect / Shutdown"))
            {
                LeaveOrShutdownFromGuiAsync();
            }
        }

        private void DrawClientControls()
        {
            ClientRoomView view = _protocol.ClientRoom;
            if (!view.IsInRoom)
            {
                if (GUILayout.Button("Create Room on Server"))
                {
                    CreateRoomOnServerFromGuiAsync();
                }

                if (GUILayout.Button("Query Available Rooms"))
                {
                    RefreshRoomsFromGuiAsync();
                }

                for (int i = 0; i < _discoveredRooms.Count; i++)
                {
                    RoomSummary summary = _discoveredRooms[i];
                    GUILayout.BeginHorizontal();
                    GUILayout.Label($"#{summary.RoomId} {summary.Name} ({summary.CurrentPlayers}/{summary.MaxPlayers}) [{summary.State}]");
                    if (GUILayout.Button("Join", GUILayout.Width(55f)))
                    {
                        JoinSpecificRoomFromGuiAsync(summary);
                    }
                    GUILayout.EndHorizontal();
                }

                return;
            }

            GUILayout.Label($"In Room #{view.RoomId} '{view.RoomName}' | State: {view.State}");
            for (int i = 0; i < view.Players.Count; i++)
            {
                ClientRoomPlayerInfo p = view.Players[i];
                string posText = _clientPositions.TryGetValue(p.Id.Value, out Vector2 pos)
                    ? $"({pos.x:F1}, {pos.y:F1})"
                    : string.Empty;
                GUILayout.Label($" - [{p.Id}] {p.DisplayName} Host:{p.IsHost} Ready:{p.IsLobbyReady} Loaded:{p.IsLoaded} {posText}");
            }

            if (view.State == RoomState.Lobby)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Ready = True"))
                {
                    _protocol.RequestSetLobbyReady(true);
                }
                if (GUILayout.Button("Ready = False"))
                {
                    _protocol.RequestSetLobbyReady(false);
                }
                GUILayout.EndHorizontal();

                if (GUILayout.Button("Start Loading (Host)"))
                {
                    _protocol.RequestStartLoading();
                }
            }
            else if (view.State == RoomState.Loading)
            {
                if (GUILayout.Button("Confirm Loaded (Pass Barrier)"))
                {
                    _protocol.NotifyClientLoaded();
                }
            }
            else if (view.State == RoomState.InGame)
            {
                if (GUILayout.Button("Send Binary Move Command (Random XZ)"))
                {
                    SendMoveCommand(UnityEngine.Random.Range(-6f, 6f), UnityEngine.Random.Range(-6f, 6f));
                }

                if (_session.Role == SessionRole.Host && _session.Rooms.TryGetRoom(view.RoomId, out IRoomInstance hostRoom))
                {
                    if (GUILayout.Button("End Match (Host)"))
                    {
                        hostRoom.EndGame();
                    }
                }
            }
            else if (view.State == RoomState.PostGame)
            {
                if (_session.Role == SessionRole.Host && _session.Rooms.TryGetRoom(view.RoomId, out IRoomInstance hostRoom))
                {
                    if (GUILayout.Button("Return To Lobby (Host)"))
                    {
                        hostRoom.ReturnToLobby();
                    }
                }
            }

            if (GUILayout.Button("Leave Room"))
            {
                _protocol.RequestLeaveRoom();
            }
        }

        private void RegisterSandboxMessages()
        {
            MessageRegistry registry = _session.MessageBus.Registry;
            registry.Register<SandboxMoveCommand>();
            registry.Register<SandboxUnitSnapshotMsg>();
        }

        private void SubscribeSandboxEvents()
        {
            _session.Rooms.OnRoomCreated += HandleServerRoomCreated;
            _session.Rooms.OnRoomDestroyed += HandleServerRoomDestroyed;
            _session.MessageBus.SubscribeServerRoom<SandboxMoveCommand>(HandleServerMoveCommand);
            _session.MessageBus.SubscribeClient<SandboxUnitSnapshotMsg>(HandleClientUnitSnapshot);
            _protocol.ClientRoom.OnLeftRoom += HandleClientLeftRoom;
        }

        private void UnsubscribeSandboxEvents()
        {
            if (_session != null)
            {
                _session.Rooms.OnRoomCreated -= HandleServerRoomCreated;
                _session.Rooms.OnRoomDestroyed -= HandleServerRoomDestroyed;
                _session.MessageBus.UnsubscribeServerRoom<SandboxMoveCommand>(HandleServerMoveCommand);
                _session.MessageBus.UnsubscribeClient<SandboxUnitSnapshotMsg>(HandleClientUnitSnapshot);
            }

            if (_protocol != null)
            {
                _protocol.ClientRoom.OnLeftRoom -= HandleClientLeftRoom;
            }
        }

        private void HandleServerRoomCreated(IRoomInstance room)
        {
            Action<RoomState, RoomState> handler = (prev, next) =>
            {
                if (next == RoomState.InGame && !room.Objects.Contains<SandboxRoomWorld>())
                {
                    room.Objects.Register(new SandboxRoomWorld(_session.MessageBus));
                }
                else if (next != RoomState.InGame)
                {
                    room.Objects.Remove<SandboxRoomWorld>();
                }
            };

            _roomStateCallbacks[room.Id] = handler;
            room.OnStateChanged += handler;
        }

        private void HandleServerRoomDestroyed(IRoomInstance room)
        {
            if (_roomStateCallbacks.TryGetValue(room.Id, out Action<RoomState, RoomState> handler))
            {
                room.OnStateChanged -= handler;
                _roomStateCallbacks.Remove(room.Id);
            }
        }

        private static void HandleServerMoveCommand(IRoomInstance room, PlayerId senderId, in SandboxMoveCommand cmd)
        {
            if (room.State == RoomState.InGame && room.Objects.TryGet(out SandboxRoomWorld world))
            {
                world.SetTarget(senderId, cmd.TargetX, cmd.TargetZ);
            }
        }

        private void HandleClientUnitSnapshot(in SandboxUnitSnapshotMsg msg)
        {
            Vector2 planarPos = new Vector2(msg.PosX, msg.PosZ);
            _clientPositions[msg.OwnerPlayerIdRaw] = planarPos;

            if (!_clientUnitViews.TryGetValue(msg.OwnerPlayerIdRaw, out GameObject cube))
            {
                cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.name = $"ClientView_Player_{msg.OwnerPlayerIdRaw}";
                _clientUnitViews.Add(msg.OwnerPlayerIdRaw, cube);
            }

            cube.transform.position = new Vector3(msg.PosX, 0.5f, msg.PosZ);
        }

        private void HandleClientLeftRoom(RoomId _)
        {
            ClearClientViews();
        }

        private void ClearClientViews()
        {
            foreach (KeyValuePair<ulong, GameObject> pair in _clientUnitViews)
            {
                if (pair.Value != null)
                {
                    Destroy(pair.Value);
                }
            }

            _clientUnitViews.Clear();
            _clientPositions.Clear();
        }

        private async void HostAndCreateRoomFromGuiAsync()
        {
            try
            {
                LobbyOperationResult result = await StartHostAndCreateRoomAsync();
                _statusLog = result.Success ? $"Hosted Room #{result.RoomId}" : result.ErrorMessage;
            }
            catch (Exception ex)
            {
                _statusLog = ex.Message;
            }
        }

        private async void ConnectAndQuickJoinFromGuiAsync()
        {
            try
            {
                LobbyOperationResult result = await ConnectAndQuickJoinAsync();
                _statusLog = result.Success ? $"Joined Room #{result.RoomId}" : result.ErrorMessage;
            }
            catch (Exception ex)
            {
                _statusLog = ex.Message;
            }
        }

        private async void CreateRoomOnServerFromGuiAsync()
        {
            try
            {
                LobbyOperationResult result = await _protocol.RequestCreateRoomAsync(new RoomConfig(_roomName, _maxPlayers), _playerName);
                _statusLog = result.Success ? $"Created Room #{result.RoomId}" : result.ErrorMessage;
            }
            catch (Exception ex)
            {
                _statusLog = ex.Message;
            }
        }

        private async void RefreshRoomsFromGuiAsync()
        {
            try
            {
                _discoveredRooms = await _protocol.RequestQueryRoomsAsync();
                _statusLog = $"Found {_discoveredRooms.Count} room(s)";
            }
            catch (Exception ex)
            {
                _statusLog = ex.Message;
            }
        }

        private async void JoinSpecificRoomFromGuiAsync(RoomSummary summary)
        {
            try
            {
                LobbyOperationResult result = await _protocol.RequestJoinRoomAsync(summary.RoomId, _playerName);
                _statusLog = result.Success ? $"Joined Room #{result.RoomId}" : result.ErrorMessage;
            }
            catch (Exception ex)
            {
                _statusLog = ex.Message;
            }
        }

        private async void LeaveOrShutdownFromGuiAsync()
        {
            try
            {
                await ShutdownSessionAsync();
            }
            catch (Exception ex)
            {
                _statusLog = ex.Message;
            }
        }

        private static string FormatPing(INetworkSession session)
        {
            return session.TryGetPingMs(out int pingMs) ? $"{pingMs} ms" : "-- ms";
        }
    }
}