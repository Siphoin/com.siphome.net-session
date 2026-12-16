using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Rooms;
using Siphome.NetSession.Core.Session;
using Siphome.NetSession.NgoAdapter.Protocol;

namespace Siphome.NetSession.NgoAdapter
{
    /// <summary>
    /// Local Direct-IP / Localhost implementation of <see cref="ILobbyProvider"/> over <see cref="NgoNetworkSession"/>
    /// and <see cref="RoomProtocolController"/> for rapid debugging and Multiplayer Play Mode testing.
    /// </summary>
    public sealed class LocalDirectLobbyProvider : ILobbyProvider
    {
        private readonly INetworkSession _session;
        private readonly RoomProtocolController _protocol;
        private readonly SessionHostConfig _defaultHostConfig;

        /// <summary>
        /// Initializes a new <see cref="LocalDirectLobbyProvider"/>.
        /// </summary>
        /// <param name="session">Network session instance.</param>
        /// <param name="protocol">Room synchronization controller attached to <paramref name="session"/>.</param>
        /// <param name="defaultHostConfig">Optional default host configuration when creating a local host.</param>
        public LocalDirectLobbyProvider(
            INetworkSession session,
            RoomProtocolController protocol,
            SessionHostConfig defaultHostConfig = null)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _protocol = protocol ?? throw new ArgumentNullException(nameof(protocol));
            _defaultHostConfig = defaultHostConfig ?? new SessionHostConfig();
        }

        /// <inheritdoc />
        public async Task<LobbyOperationResult> CreateLobbyAsync(RoomConfig config, CancellationToken cancellationToken = default)
        {
            if (config == null)
            {
                return LobbyOperationResult.Failed("RoomConfig cannot be null.");
            }

            if (_session.ConnectionState == SessionConnectionState.Disconnected)
            {
                if (!_session.StartHost(_defaultHostConfig))
                {
                    return LobbyOperationResult.Failed("Failed to start NGO Host.");
                }
            }

            if (_session.Role == SessionRole.Host)
            {
                PlayerId hostId = _session.LocalPlayerId;
                IRoomInstance room = _session.Rooms.CreateRoom(config, hostId);
                room.OpenLobby();

                SessionPlayer hostPlayer = new SessionPlayer(hostId, _defaultHostConfig.HostPlayerName, isHost: true);
                if (!_session.Rooms.TryJoinRoom(room.Id, hostPlayer))
                {
                    _session.Rooms.DestroyRoom(room.Id);
                    return LobbyOperationResult.Failed("Host could not join newly created room.");
                }

                return LobbyOperationResult.Succeeded(room.Id);
            }

            if (_session.Role == SessionRole.Client && _session.ConnectionState == SessionConnectionState.Connected)
            {
                return await _protocol.RequestCreateRoomAsync(config, _defaultHostConfig.HostPlayerName, cancellationToken);
            }

            return LobbyOperationResult.Failed($"Cannot create lobby in role {_session.Role} and state {_session.ConnectionState}.");
        }

        /// <inheritdoc />
        public async Task<LobbyOperationResult> JoinLobbyAsync(
            RoomSummary summary,
            string playerName,
            CancellationToken cancellationToken = default)
        {
            string effectiveName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName;

            if (_session.ConnectionState == SessionConnectionState.Disconnected)
            {
                SessionClientConfig clientConfig = new SessionClientConfig
                {
                    Address = string.IsNullOrWhiteSpace(summary.Address) ? "127.0.0.1" : summary.Address,
                    Port = summary.Port == 0 ? (ushort)7777 : summary.Port,
                    PlayerName = effectiveName
                };

                bool connected = await ConnectClientAndWaitAsync(clientConfig, cancellationToken);
                if (!connected)
                {
                    return LobbyOperationResult.Failed($"Failed to connect to {clientConfig.Address}:{clientConfig.Port}.");
                }
            }

            if (_session.ConnectionState != SessionConnectionState.Connected)
            {
                return LobbyOperationResult.Failed("Client is not connected.");
            }

            return await _protocol.RequestJoinRoomAsync(summary.RoomId, effectiveName, cancellationToken);
        }

        /// <inheritdoc />
        public Task LeaveLobbyAsync(CancellationToken cancellationToken = default)
        {
            if (_session.Role == SessionRole.Client && _protocol.ClientRoom.IsInRoom)
            {
                _protocol.RequestLeaveRoom();
            }

            _session.Shutdown();
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<RoomSummary>> QueryLobbiesAsync(CancellationToken cancellationToken = default)
        {
            if (_session.ConnectionState != SessionConnectionState.Connected || _session.Role == SessionRole.DedicatedServer)
            {
                return Array.Empty<RoomSummary>();
            }

            return await _protocol.RequestQueryRoomsAsync(cancellationToken);
        }

        private Task<bool> ConnectClientAndWaitAsync(SessionClientConfig config, CancellationToken cancellationToken)
        {
            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            void HandleStateChanged(SessionConnectionState _, SessionConnectionState next)
            {
                if (next == SessionConnectionState.Connected)
                {
                    _session.OnConnectionStateChanged -= HandleStateChanged;
                    tcs.TrySetResult(true);
                }
                else if (next == SessionConnectionState.Disconnected)
                {
                    _session.OnConnectionStateChanged -= HandleStateChanged;
                    tcs.TrySetResult(false);
                }
            }

            _session.OnConnectionStateChanged += HandleStateChanged;

            if (cancellationToken.CanBeCanceled)
            {
                cancellationToken.Register(() =>
                {
                    _session.OnConnectionStateChanged -= HandleStateChanged;
                    tcs.TrySetCanceled();
                });
            }

            if (!_session.StartClient(config))
            {
                _session.OnConnectionStateChanged -= HandleStateChanged;
                tcs.TrySetResult(false);
            }

            return tcs.Task;
        }
    }
}