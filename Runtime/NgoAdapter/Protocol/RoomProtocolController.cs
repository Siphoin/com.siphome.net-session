using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;
using Siphome.NetSession.Core.Session;

namespace Siphome.NetSession.NgoAdapter.Protocol
{
    /// <summary>
    /// Synchronizes room creation, joining, lobby readiness, loading barriers, and state changes
    /// between server <see cref="IRoomService"/> and client <see cref="ClientRoomView"/> over <see cref="INetworkMessageBus"/>.
    /// </summary>
    public sealed class RoomProtocolController : IDisposable
    {
        private readonly INetworkSession _session;
        private readonly Dictionary<RoomId, Action<RoomState, RoomState>> _stateCallbacks;
        private readonly Dictionary<RoomId, Action<ISessionPlayer, bool>> _readyCallbacks;
        private readonly Dictionary<RoomId, Action<ISessionPlayer>> _loadedCallbacks;
        private readonly List<RoomSummary> _queryScratch;
        private RoomId[] _roomIdScratch;
        private PlayerId[] _playerIdScratch;
        private TaskCompletionSource<LobbyOperationResult> _pendingJoinOrCreateTcs;
        private TaskCompletionSource<IReadOnlyList<RoomSummary>> _pendingQueryTcs;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new <see cref="RoomProtocolController"/> attached to <paramref name="session"/>.
        /// </summary>
        /// <param name="session">Active network session.</param>
        public RoomProtocolController(INetworkSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            ClientRoom = new ClientRoomView();
            _stateCallbacks = new Dictionary<RoomId, Action<RoomState, RoomState>>(8);
            _readyCallbacks = new Dictionary<RoomId, Action<ISessionPlayer, bool>>(8);
            _loadedCallbacks = new Dictionary<RoomId, Action<ISessionPlayer>>(8);
            _queryScratch = new List<RoomSummary>(16);
            _roomIdScratch = new RoomId[16];
            _playerIdScratch = new PlayerId[32];

            RegisterProtocolMessages(_session.MessageBus.Registry);
            SubscribeEvents();
        }

        /// <summary>
        /// Gets the client-side synchronized mirror of the currently joined room.
        /// </summary>
        public ClientRoomView ClientRoom { get; }

        /// <summary>
        /// Sends a client request to create and join a new room on the server.
        /// </summary>
        /// <param name="config">Room configuration.</param>
        /// <param name="playerName">Creator display name.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>Operation result with the created <see cref="RoomId"/>.</returns>
        public Task<LobbyOperationResult> RequestCreateRoomAsync(
            RoomConfig config,
            string playerName,
            CancellationToken cancellationToken = default)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            TaskCompletionSource<LobbyOperationResult> tcs = BeginPendingJoinOrCreate(cancellationToken);
            _session.MessageBus.SendToServer(new CreateRoomRequestMsg
            {
                RoomName = config.Name,
                MaxPlayers = config.MaxPlayers,
                AllowJoinInProgress = config.AllowJoinInProgress,
                PlayerName = playerName
            });
            return tcs.Task;
        }

        /// <summary>
        /// Sends a client request to join an existing room (or <see cref="RoomId.Invalid"/> for quick-join).
        /// </summary>
        /// <param name="roomId">Target room identifier, or invalid for first open lobby.</param>
        /// <param name="playerName">Joining player display name.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>Operation result.</returns>
        public Task<LobbyOperationResult> RequestJoinRoomAsync(
            RoomId roomId,
            string playerName,
            CancellationToken cancellationToken = default)
        {
            TaskCompletionSource<LobbyOperationResult> tcs = BeginPendingJoinOrCreate(cancellationToken);
            _session.MessageBus.SendToServer(new JoinRoomRequestMsg
            {
                RoomIdValue = roomId.Value,
                PlayerName = playerName
            });
            return tcs.Task;
        }

        /// <summary>
        /// Sends a client request to query all active rooms on the server.
        /// </summary>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>List of room summaries.</returns>
        public Task<IReadOnlyList<RoomSummary>> RequestQueryRoomsAsync(CancellationToken cancellationToken = default)
        {
            _pendingQueryTcs?.TrySetCanceled();
            TaskCompletionSource<IReadOnlyList<RoomSummary>> tcs =
                new TaskCompletionSource<IReadOnlyList<RoomSummary>>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingQueryTcs = tcs;

            if (cancellationToken.CanBeCanceled)
            {
                cancellationToken.Register(() => tcs.TrySetCanceled());
            }

            _session.MessageBus.SendToServer(new QueryRoomsRequestMsg());
            return tcs.Task;
        }

        /// <summary>
        /// Sends a client request to leave the current room.
        /// </summary>
        public void RequestLeaveRoom()
        {
            _session.MessageBus.SendToServer(new LeaveRoomRequestMsg());
        }

        /// <summary>
        /// Sends a client request updating the local player's lobby readiness flag.
        /// </summary>
        /// <param name="isReady">New lobby-ready state.</param>
        public void RequestSetLobbyReady(bool isReady)
        {
            _session.MessageBus.SendToServer(new SetLobbyReadyRequestMsg { IsReady = isReady });
        }

        /// <summary>
        /// Sends a client request asking the room to transition from Lobby to Loading.
        /// </summary>
        public void RequestStartLoading()
        {
            _session.MessageBus.SendToServer(new StartRoomLoadingRequestMsg());
        }

        /// <summary>
        /// Notifies the server that this client finished loading so the Loading barrier can advance to InGame.
        /// </summary>
        public void NotifyClientLoaded()
        {
            _session.MessageBus.SendToServer(new ClientLoadedNoticeMsg());
        }

        /// <summary>
        /// Detaches all protocol listeners and cancels pending async requests.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _pendingJoinOrCreateTcs?.TrySetCanceled();
            _pendingQueryTcs?.TrySetCanceled();
            UnsubscribeEvents();
            ClientRoom.Clear();
        }

        private TaskCompletionSource<LobbyOperationResult> BeginPendingJoinOrCreate(CancellationToken cancellationToken)
        {
            _pendingJoinOrCreateTcs?.TrySetCanceled();
            TaskCompletionSource<LobbyOperationResult> tcs =
                new TaskCompletionSource<LobbyOperationResult>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingJoinOrCreateTcs = tcs;

            if (cancellationToken.CanBeCanceled)
            {
                cancellationToken.Register(() => tcs.TrySetCanceled());
            }

            return tcs;
        }

        private static void RegisterProtocolMessages(MessageRegistry registry)
        {
            registry.Register<CreateRoomRequestMsg>();
            registry.Register<JoinRoomRequestMsg>();
            registry.Register<LeaveRoomRequestMsg>();
            registry.Register<RoomJoinedResponseMsg>();
            registry.Register<RoomStateChangedMsg>();
            registry.Register<RoomPlayerSnapshotMsg>();
            registry.Register<RoomPlayerRemovedMsg>();
            registry.Register<SetLobbyReadyRequestMsg>();
            registry.Register<StartRoomLoadingRequestMsg>();
            registry.Register<ClientLoadedNoticeMsg>();
            registry.Register<QueryRoomsRequestMsg>();
            registry.Register<QueryRoomsResponseMsg>();
        }

        private void SubscribeEvents()
        {
            _session.OnConnectionStateChanged += HandleConnectionStateChanged;
            _session.Rooms.OnRoomCreated += HandleRoomCreated;
            _session.Rooms.OnRoomDestroyed += HandleRoomDestroyed;
            _session.Rooms.OnPlayerJoinedRoom += HandlePlayerJoinedRoom;
            _session.Rooms.OnPlayerLeftRoom += HandlePlayerLeftRoom;

            INetworkMessageBus bus = _session.MessageBus;
            bus.SubscribeServerSession<CreateRoomRequestMsg>(HandleCreateRoomRequest);
            bus.SubscribeServerSession<JoinRoomRequestMsg>(HandleJoinRoomRequest);
            bus.SubscribeServerSession<LeaveRoomRequestMsg>(HandleLeaveRoomRequest);
            bus.SubscribeServerSession<QueryRoomsRequestMsg>(HandleQueryRoomsRequest);
            bus.SubscribeServerRoom<SetLobbyReadyRequestMsg>(HandleSetLobbyReadyRequest);
            bus.SubscribeServerRoom<StartRoomLoadingRequestMsg>(HandleStartLoadingRequest);
            bus.SubscribeServerRoom<ClientLoadedNoticeMsg>(HandleClientLoadedNotice);

            bus.SubscribeClient<RoomJoinedResponseMsg>(HandleRoomJoinedResponse);
            bus.SubscribeClient<RoomStateChangedMsg>(HandleRoomStateChangedClient);
            bus.SubscribeClient<RoomPlayerSnapshotMsg>(HandleRoomPlayerSnapshotClient);
            bus.SubscribeClient<RoomPlayerRemovedMsg>(HandleRoomPlayerRemovedClient);
            bus.SubscribeClient<QueryRoomsResponseMsg>(HandleQueryRoomsResponseClient);
        }

        private void UnsubscribeEvents()
        {
            _session.OnConnectionStateChanged -= HandleConnectionStateChanged;
            _session.Rooms.OnRoomCreated -= HandleRoomCreated;
            _session.Rooms.OnRoomDestroyed -= HandleRoomDestroyed;
            _session.Rooms.OnPlayerJoinedRoom -= HandlePlayerJoinedRoom;
            _session.Rooms.OnPlayerLeftRoom -= HandlePlayerLeftRoom;

            INetworkMessageBus bus = _session.MessageBus;
            bus.UnsubscribeServerSession<CreateRoomRequestMsg>(HandleCreateRoomRequest);
            bus.UnsubscribeServerSession<JoinRoomRequestMsg>(HandleJoinRoomRequest);
            bus.UnsubscribeServerSession<LeaveRoomRequestMsg>(HandleLeaveRoomRequest);
            bus.UnsubscribeServerSession<QueryRoomsRequestMsg>(HandleQueryRoomsRequest);
            bus.UnsubscribeServerRoom<SetLobbyReadyRequestMsg>(HandleSetLobbyReadyRequest);
            bus.UnsubscribeServerRoom<StartRoomLoadingRequestMsg>(HandleStartLoadingRequest);
            bus.UnsubscribeServerRoom<ClientLoadedNoticeMsg>(HandleClientLoadedNotice);

            bus.UnsubscribeClient<RoomJoinedResponseMsg>(HandleRoomJoinedResponse);
            bus.UnsubscribeClient<RoomStateChangedMsg>(HandleRoomStateChangedClient);
            bus.UnsubscribeClient<RoomPlayerSnapshotMsg>(HandleRoomPlayerSnapshotClient);
            bus.UnsubscribeClient<RoomPlayerRemovedMsg>(HandleRoomPlayerRemovedClient);
            bus.UnsubscribeClient<QueryRoomsResponseMsg>(HandleQueryRoomsResponseClient);
        }

        private void HandleConnectionStateChanged(SessionConnectionState previous, SessionConnectionState next)
        {
            if (next == SessionConnectionState.Disconnected)
            {
                ClientRoom.Clear();
                _pendingJoinOrCreateTcs?.TrySetResult(LobbyOperationResult.Failed("Disconnected from session."));
                _pendingJoinOrCreateTcs = null;
                _pendingQueryTcs?.TrySetCanceled();
                _pendingQueryTcs = null;
            }
        }

        private void HandleRoomCreated(IRoomInstance room)
        {
            Action<RoomState, RoomState> stateHandler = (prev, next) =>
            {
                _session.MessageBus.SendToRoom(room.Id, new RoomStateChangedMsg
                {
                    RoomIdValue = room.Id.Value,
                    PreviousStateByte = (byte)prev,
                    NewStateByte = (byte)next
                });
            };

            _stateCallbacks[room.Id] = stateHandler;
            room.OnStateChanged += stateHandler;

            if (room is RoomInstance concrete)
            {
                Action<ISessionPlayer, bool> readyHandler = (player, _) => BroadcastPlayerSnapshot(room.Id, player);
                Action<ISessionPlayer> loadedHandler = player => BroadcastPlayerSnapshot(room.Id, player);
                _readyCallbacks[room.Id] = readyHandler;
                _loadedCallbacks[room.Id] = loadedHandler;
                concrete.OnPlayerLobbyReadyChanged += readyHandler;
                concrete.OnPlayerLoaded += loadedHandler;
            }
        }

        private void HandleRoomDestroyed(IRoomInstance room)
        {
            if (_stateCallbacks.TryGetValue(room.Id, out Action<RoomState, RoomState> stateHandler))
            {
                room.OnStateChanged -= stateHandler;
                _stateCallbacks.Remove(room.Id);
            }

            if (room is RoomInstance concrete)
            {
                if (_readyCallbacks.TryGetValue(room.Id, out Action<ISessionPlayer, bool> readyHandler))
                {
                    concrete.OnPlayerLobbyReadyChanged -= readyHandler;
                    _readyCallbacks.Remove(room.Id);
                }

                if (_loadedCallbacks.TryGetValue(room.Id, out Action<ISessionPlayer> loadedHandler))
                {
                    concrete.OnPlayerLoaded -= loadedHandler;
                    _loadedCallbacks.Remove(room.Id);
                }
            }
        }

        private void HandlePlayerJoinedRoom(IRoomInstance room, ISessionPlayer joinedPlayer)
        {
            _session.MessageBus.SendToPlayer(joinedPlayer.Id, new RoomJoinedResponseMsg
            {
                Success = true,
                RoomIdValue = room.Id.Value,
                RoomName = room.Config.Name,
                MaxPlayers = room.Config.MaxPlayers,
                RoomStateByte = (byte)room.State,
                HasHost = room.HostPlayerId.IsValid,
                HostPlayerIdRaw = room.HostPlayerId.IsValid ? room.HostPlayerId.Value : 0UL
            });

            if (_playerIdScratch.Length < room.PlayerCount)
            {
                _playerIdScratch = new PlayerId[room.PlayerCount];
            }

            int count = room.GetPlayerIds(_playerIdScratch);
            for (int i = 0; i < count; i++)
            {
                if (room.TryGetPlayer(_playerIdScratch[i], out ISessionPlayer existing))
                {
                    _session.MessageBus.SendToPlayer(joinedPlayer.Id, BuildSnapshot(room.Id, existing));
                }
            }

            _session.MessageBus.SendToRoom(
                room.Id,
                BuildSnapshot(room.Id, joinedPlayer),
                PacketDelivery.ReliableSequenced,
                excludePlayerId: joinedPlayer.Id);
        }

        private void HandlePlayerLeftRoom(IRoomInstance room, ISessionPlayer leftPlayer)
        {
            _session.MessageBus.SendToRoom(room.Id, new RoomPlayerRemovedMsg
            {
                RoomIdValue = room.Id.Value,
                PlayerIdRaw = leftPlayer.Id.Value
            });
        }

        private void HandleCreateRoomRequest(PlayerId senderId, in CreateRoomRequestMsg msg)
        {
            if (_session.Rooms.TryGetRoomForPlayer(senderId, out _))
            {
                SendJoinFailure(senderId, "Player is already inside another room.");
                return;
            }

            int maxPlayers = msg.MaxPlayers > 0 ? msg.MaxPlayers : 4;
            RoomConfig config = new RoomConfig(msg.RoomName, maxPlayers, msg.AllowJoinInProgress);
            IRoomInstance room = _session.Rooms.CreateRoom(config, senderId);
            room.OpenLobby();

            if (!_session.Rooms.TryJoinRoom(room.Id, new SessionPlayer(senderId, msg.PlayerName, isHost: true)))
            {
                _session.Rooms.DestroyRoom(room.Id);
                SendJoinFailure(senderId, "Failed to join created room.");
            }
        }

        private void HandleJoinRoomRequest(PlayerId senderId, in JoinRoomRequestMsg msg)
        {
            IRoomInstance targetRoom = null;
            if (msg.RoomIdValue == 0U)
            {
                targetRoom = FindFirstOpenLobbyRoom();
            }
            else
            {
                _session.Rooms.TryGetRoom(new RoomId(msg.RoomIdValue), out targetRoom);
            }

            if (targetRoom == null)
            {
                SendJoinFailure(senderId, "No open room found.");
                return;
            }

            bool isHost = targetRoom.HostPlayerId.IsValid && targetRoom.HostPlayerId == senderId;
            if (!_session.Rooms.TryJoinRoom(targetRoom.Id, new SessionPlayer(senderId, msg.PlayerName, isHost)))
            {
                SendJoinFailure(senderId, "Room rejected join request (full, closed, or player already in a room).");
            }
        }

        private void HandleLeaveRoomRequest(PlayerId senderId, in LeaveRoomRequestMsg msg)
        {
            if (_session.Rooms.TryLeaveRoom(senderId, out RoomId leftRoomId))
            {
                _session.MessageBus.SendToPlayer(senderId, new RoomPlayerRemovedMsg
                {
                    RoomIdValue = leftRoomId.Value,
                    PlayerIdRaw = senderId.Value
                });
            }
        }

        private void HandleQueryRoomsRequest(PlayerId senderId, in QueryRoomsRequestMsg msg)
        {
            _queryScratch.Clear();
            int roomCount = _session.Rooms.RoomCount;
            if (roomCount > 0)
            {
                if (_roomIdScratch.Length < roomCount)
                {
                    _roomIdScratch = new RoomId[roomCount];
                }

                int written = _session.Rooms.GetRoomIds(_roomIdScratch);
                for (int i = 0; i < written; i++)
                {
                    if (_session.Rooms.TryGetRoom(_roomIdScratch[i], out IRoomInstance room))
                    {
                        _queryScratch.Add(new RoomSummary(
                            room.Id,
                            room.Config.Name,
                            room.PlayerCount,
                            room.Config.MaxPlayers,
                            room.State));
                    }
                }
            }

            _session.MessageBus.SendToPlayer(senderId, new QueryRoomsResponseMsg { Rooms = _queryScratch });
        }

        private void HandleSetLobbyReadyRequest(IRoomInstance room, PlayerId senderId, in SetLobbyReadyRequestMsg msg)
        {
            room.SetPlayerLobbyReady(senderId, msg.IsReady);
        }

        private void HandleStartLoadingRequest(IRoomInstance room, PlayerId senderId, in StartRoomLoadingRequestMsg msg)
        {
            // Server-owned rooms (no HostPlayerId) can only be started by server authority, not by arbitrary clients.
            if (!room.HostPlayerId.IsValid || room.HostPlayerId != senderId)
            {
                return;
            }

            room.BeginLoading();
        }

        private void HandleClientLoadedNotice(IRoomInstance room, PlayerId senderId, in ClientLoadedNoticeMsg msg)
        {
            room.MarkPlayerLoaded(senderId);
        }

        private void HandleRoomJoinedResponse(in RoomJoinedResponseMsg msg)
        {
            if (msg.Success)
            {
                ClientRoom.ApplyJoined(in msg);
                _pendingJoinOrCreateTcs?.TrySetResult(LobbyOperationResult.Succeeded(new RoomId(msg.RoomIdValue)));
            }
            else
            {
                _pendingJoinOrCreateTcs?.TrySetResult(LobbyOperationResult.Failed(msg.ErrorMessage));
            }

            _pendingJoinOrCreateTcs = null;
        }

        private void HandleRoomStateChangedClient(in RoomStateChangedMsg msg)
        {
            ClientRoom.ApplyStateChanged(in msg);
        }

        private void HandleRoomPlayerSnapshotClient(in RoomPlayerSnapshotMsg msg)
        {
            ClientRoom.ApplyPlayerSnapshot(in msg);
        }

        private void HandleRoomPlayerRemovedClient(in RoomPlayerRemovedMsg msg)
        {
            ClientRoom.ApplyPlayerRemoved(in msg, _session.LocalPlayerId);
        }

        private void HandleQueryRoomsResponseClient(in QueryRoomsResponseMsg msg)
        {
            IReadOnlyList<RoomSummary> result = msg.Rooms != null
                ? (IReadOnlyList<RoomSummary>)msg.Rooms
                : Array.Empty<RoomSummary>();
            _pendingQueryTcs?.TrySetResult(result);
            _pendingQueryTcs = null;
        }

        private void BroadcastPlayerSnapshot(RoomId roomId, ISessionPlayer player)
        {
            _session.MessageBus.SendToRoom(roomId, BuildSnapshot(roomId, player));
        }

        private static RoomPlayerSnapshotMsg BuildSnapshot(RoomId roomId, ISessionPlayer player)
        {
            return new RoomPlayerSnapshotMsg
            {
                RoomIdValue = roomId.Value,
                PlayerIdRaw = player.Id.Value,
                DisplayName = player.DisplayName,
                IsHost = player.IsHost,
                IsLobbyReady = player.IsLobbyReady,
                IsLoaded = player.IsLoaded
            };
        }

        private void SendJoinFailure(PlayerId targetId, string error)
        {
            _session.MessageBus.SendToPlayer(targetId, new RoomJoinedResponseMsg
            {
                Success = false,
                ErrorMessage = error
            });
        }

        private IRoomInstance FindFirstOpenLobbyRoom()
        {
            int count = _session.Rooms.RoomCount;
            if (count == 0)
            {
                return null;
            }

            if (_roomIdScratch.Length < count)
            {
                _roomIdScratch = new RoomId[count];
            }

            int written = _session.Rooms.GetRoomIds(_roomIdScratch);
            for (int i = 0; i < written; i++)
            {
                if (_session.Rooms.TryGetRoom(_roomIdScratch[i], out IRoomInstance room)
                    && room.State == RoomState.Lobby
                    && room.PlayerCount < room.Config.MaxPlayers)
                {
                    return room;
                }
            }

            return null;
        }
    }
}