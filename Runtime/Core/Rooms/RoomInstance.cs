using System;
using System.Collections.Generic;
using Siphome.NetSession.Core.Data;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Concrete isolated room simulation unit holding player roster, state machine, custom data, and scoped objects.
    /// </summary>
    public sealed class RoomInstance : IRoomInstance, IDisposable
    {
        private readonly RoomStateMachine _stateMachine;
        private readonly CustomDataContainer _customData;
        private readonly RoomObjectContainer _objects;
        private readonly List<SessionPlayer> _players;
        private readonly Dictionary<PlayerId, int> _playerIndexLookup;
        private PlayerId[] _barrierScratchBuffer;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new <see cref="RoomInstance"/>.
        /// </summary>
        /// <param name="id">Unique room identifier.</param>
        /// <param name="config">Room configuration.</param>
        /// <param name="hostPlayerId">Optional host player identifier, or <see cref="PlayerId.Invalid"/>.</param>
        public RoomInstance(RoomId id, RoomConfig config, PlayerId hostPlayerId = default)
        {
            if (!id.IsValid)
            {
                throw new ArgumentException("RoomId must be valid.", nameof(id));
            }

            Id = id;
            Config = config ?? throw new ArgumentNullException(nameof(config));
            HostPlayerId = hostPlayerId;
            _stateMachine = new RoomStateMachine();
            _customData = new CustomDataContainer();
            _objects = new RoomObjectContainer(this);
            _players = new List<SessionPlayer>(config.MaxPlayers);
            _playerIndexLookup = new Dictionary<PlayerId, int>(config.MaxPlayers);
            _barrierScratchBuffer = new PlayerId[config.MaxPlayers];

            _stateMachine.OnStateChanged += HandleStateChanged;
        }

        /// <inheritdoc />
        public RoomId Id { get; }

        /// <inheritdoc />
        public RoomConfig Config { get; }

        /// <inheritdoc />
        public RoomState State => _stateMachine.CurrentState;

        /// <inheritdoc />
        public float StateElapsedTime { get; private set; }

        /// <inheritdoc />
        public PlayerId HostPlayerId { get; private set; }

        /// <inheritdoc />
        public int PlayerCount => _players.Count;

        /// <inheritdoc />
        public ICustomDataContainer CustomData => _customData;

        /// <inheritdoc />
        public IRoomObjectContainer Objects => _objects;

        /// <inheritdoc />
        public event Action<RoomState, RoomState> OnStateChanged;

        /// <inheritdoc />
        public event Action<ISessionPlayer> OnPlayerJoined;

        /// <inheritdoc />
        public event Action<ISessionPlayer> OnPlayerLeft;

        /// <summary>
        /// Raised when a player's lobby readiness changes as (player, isReady).
        /// </summary>
        public event Action<ISessionPlayer, bool> OnPlayerLobbyReadyChanged;

        /// <summary>
        /// Raised when a player reports completion of loading during <see cref="RoomState.Loading"/>.
        /// </summary>
        public event Action<ISessionPlayer> OnPlayerLoaded;

        /// <inheritdoc />
        public bool ContainsPlayer(PlayerId playerId)
        {
            return _playerIndexLookup.ContainsKey(playerId);
        }

        /// <inheritdoc />
        public bool TryGetPlayer(PlayerId playerId, out ISessionPlayer player)
        {
            if (_playerIndexLookup.TryGetValue(playerId, out int index))
            {
                player = _players[index];
                return true;
            }

            player = null;
            return false;
        }

        /// <inheritdoc />
        public int GetPlayerIds(Span<PlayerId> destination)
        {
            int count = _players.Count < destination.Length ? _players.Count : destination.Length;
            for (int i = 0; i < count; i++)
            {
                destination[i] = _players[i].Id;
            }

            return count;
        }

        /// <inheritdoc />
        public bool AreAllPlayersLobbyReady()
        {
            if (_players.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < _players.Count; i++)
            {
                if (!_players[i].IsLobbyReady)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Checks whether a new player can currently join this room based on capacity and state rules.
        /// </summary>
        /// <returns>True if joining is permitted.</returns>
        public bool CanAcceptPlayer()
        {
            if (_isDisposed || _players.Count >= Config.MaxPlayers)
            {
                return false;
            }

            return State == RoomState.Lobby || (State == RoomState.InGame && Config.AllowJoinInProgress);
        }

        /// <summary>
        /// Adds <paramref name="player"/> to this room if allowed by capacity and state rules.
        /// </summary>
        /// <param name="player">Player instance to add.</param>
        /// <returns>True if added; otherwise false.</returns>
        internal bool TryAddPlayer(SessionPlayer player)
        {
            if (player == null || !CanAcceptPlayer() || _playerIndexLookup.ContainsKey(player.Id))
            {
                return false;
            }

            player.IsHost = HostPlayerId.IsValid && player.Id == HostPlayerId;
            player.IsLobbyReady = false;
            player.IsLoaded = false;

            int index = _players.Count;
            _players.Add(player);
            _playerIndexLookup.Add(player.Id, index);

            OnPlayerJoined?.Invoke(player);
            return true;
        }

        /// <summary>
        /// Removes a player from this room in O(1) time and updates loading barrier and host status.
        /// </summary>
        /// <param name="playerId">Identifier of the player to remove.</param>
        /// <param name="removedPlayer">Outputs the removed player instance.</param>
        /// <returns>True if the player existed and was removed.</returns>
        internal bool TryRemovePlayer(PlayerId playerId, out SessionPlayer removedPlayer)
        {
            if (!_playerIndexLookup.TryGetValue(playerId, out int index))
            {
                removedPlayer = null;
                return false;
            }

            removedPlayer = _players[index];
            int lastIndex = _players.Count - 1;

            if (index != lastIndex)
            {
                SessionPlayer swapped = _players[lastIndex];
                _players[index] = swapped;
                _playerIndexLookup[swapped.Id] = index;
            }

            _players.RemoveAt(lastIndex);
            _playerIndexLookup.Remove(playerId);

            if (HostPlayerId == playerId)
            {
                removedPlayer.IsHost = false;
                HostPlayerId = PlayerId.Invalid;
            }

            _stateMachine.NotifyPlayerRemoved(playerId, _players.Count);
            OnPlayerLeft?.Invoke(removedPlayer);
            return true;
        }

        /// <inheritdoc />
        public bool OpenLobby()
        {
            return !_isDisposed && _stateMachine.TryOpenLobby();
        }

        /// <inheritdoc />
        public bool SetPlayerLobbyReady(PlayerId playerId, bool isReady)
        {
            if (_isDisposed || State != RoomState.Lobby)
            {
                return false;
            }

            if (!_playerIndexLookup.TryGetValue(playerId, out int index))
            {
                return false;
            }

            SessionPlayer player = _players[index];
            if (player.IsLobbyReady == isReady)
            {
                return true;
            }

            player.IsLobbyReady = isReady;
            OnPlayerLobbyReadyChanged?.Invoke(player, isReady);
            return true;
        }

        /// <inheritdoc />
        public bool BeginLoading()
        {
            if (_isDisposed || _players.Count == 0)
            {
                return false;
            }

            if (_barrierScratchBuffer.Length < _players.Count)
            {
                _barrierScratchBuffer = new PlayerId[_players.Count];
            }

            for (int i = 0; i < _players.Count; i++)
            {
                _players[i].IsLoaded = false;
                _barrierScratchBuffer[i] = _players[i].Id;
            }

            return _stateMachine.TryBeginLoading(new ReadOnlySpan<PlayerId>(_barrierScratchBuffer, 0, _players.Count));
        }

        /// <inheritdoc />
        public bool MarkPlayerLoaded(PlayerId playerId)
        {
            if (_isDisposed || !_playerIndexLookup.TryGetValue(playerId, out int index))
            {
                return false;
            }

            SessionPlayer player = _players[index];
            player.IsLoaded = true;
            OnPlayerLoaded?.Invoke(player);

            return _stateMachine.MarkPlayerLoaded(playerId, _players.Count);
        }

        /// <inheritdoc />
        public bool ForceCompleteLoading()
        {
            return !_isDisposed && _stateMachine.TryForceCompleteLoading();
        }

        /// <inheritdoc />
        public bool EndGame()
        {
            return !_isDisposed && _stateMachine.TryEndGame();
        }
        /// <inheritdoc />
        public bool ReturnToLobby()
        {
            if (_isDisposed || State != RoomState.PostGame)
            {
                return false;
            }

            // Reset readiness before broadcasting Lobby state transition so clients observe clean flags on arrival.
            ResetPlayerReadinessFlags();
            return _stateMachine.TryReturnToLobby();
        }

        /// <inheritdoc />
        public void ResetToIdle()
        {
            if (_isDisposed)
            {
                return;
            }

            ResetPlayerReadinessFlags();
            _stateMachine.Reset();
        }

        /// <summary>
        /// Advances this room's state timer and ticks all <see cref="IRoomTickable"/> objects inside this room.
        /// </summary>
        /// <param name="deltaTime">Elapsed simulation time in seconds.</param>
        public void Tick(float deltaTime)
        {
            if (_isDisposed)
            {
                return;
            }

            StateElapsedTime += deltaTime;
            _objects.Tick(deltaTime);
        }

        /// <summary>
        /// Disposes all room-scoped objects and clears player and custom state.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _stateMachine.OnStateChanged -= HandleStateChanged;
            _objects.Dispose();
            _customData.Clear();
            _players.Clear();
            _playerIndexLookup.Clear();
        }

        private void ResetPlayerReadinessFlags()
        {
            for (int i = 0; i < _players.Count; i++)
            {
                SessionPlayer player = _players[i];
                bool wasReady = player.IsLobbyReady;
                player.IsLobbyReady = false;
                player.IsLoaded = false;

                if (wasReady)
                {
                    OnPlayerLobbyReadyChanged?.Invoke(player, false);
                }
            }
        }

        private void HandleStateChanged(RoomState previous, RoomState next)
        {
            StateElapsedTime = 0f;
            OnStateChanged?.Invoke(previous, next);
        }
    }
}