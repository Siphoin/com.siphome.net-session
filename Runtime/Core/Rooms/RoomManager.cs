using System;
using System.Collections.Generic;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Instance-based multi-room manager supporting both single-room Host and N-room Dedicated Server topologies.
    /// </summary>
    public sealed class RoomManager : IRoomService, IDisposable
    {
        private readonly Dictionary<RoomId, RoomInstance> _rooms;
        private readonly Dictionary<PlayerId, RoomId> _playerToRoom;
        private readonly List<RoomInstance> _tickScratch;
        private PlayerId[] _playerIdScratch;
        private uint _nextRoomIdValue;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new <see cref="RoomManager"/>.
        /// </summary>
        /// <param name="initialRoomCapacity">Initial dictionary capacity for active rooms.</param>
        public RoomManager(int initialRoomCapacity = 8)
        {
            _rooms = new Dictionary<RoomId, RoomInstance>(initialRoomCapacity);
            _playerToRoom = new Dictionary<PlayerId, RoomId>(initialRoomCapacity * 8);
            _tickScratch = new List<RoomInstance>(initialRoomCapacity);
            _playerIdScratch = new PlayerId[32];
            _nextRoomIdValue = 1U;
        }

        /// <inheritdoc />
        public int RoomCount => _rooms.Count;

        /// <inheritdoc />
        public event Action<IRoomInstance> OnRoomCreated;

        /// <inheritdoc />
        public event Action<IRoomInstance> OnRoomDestroyed;

        /// <inheritdoc />
        public event Action<IRoomInstance, ISessionPlayer> OnPlayerJoinedRoom;

        /// <inheritdoc />
        public event Action<IRoomInstance, ISessionPlayer> OnPlayerLeftRoom;

        /// <inheritdoc />
        public IRoomInstance CreateRoom(RoomConfig config, PlayerId hostPlayerId = default)
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(RoomManager));
            }

            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            RoomId id = AllocateNextRoomId();
            RoomInstance room = new RoomInstance(id, config, hostPlayerId);
            _rooms.Add(id, room);

            OnRoomCreated?.Invoke(room);
            return room;
        }

        /// <inheritdoc />
        public bool DestroyRoom(RoomId roomId)
        {
            if (!_rooms.TryGetValue(roomId, out RoomInstance room))
            {
                return false;
            }

            OnRoomDestroyed?.Invoke(room);

            int count = room.PlayerCount;
            if (count > 0)
            {
                if (_playerIdScratch.Length < count)
                {
                    _playerIdScratch = new PlayerId[count];
                }

                int written = room.GetPlayerIds(_playerIdScratch);
                for (int i = 0; i < written; i++)
                {
                    PlayerId pid = _playerIdScratch[i];
                    if (room.TryRemovePlayer(pid, out SessionPlayer removed))
                    {
                        _playerToRoom.Remove(pid);
                        OnPlayerLeftRoom?.Invoke(room, removed);
                    }
                }
            }

            _rooms.Remove(roomId);
            room.Dispose();
            return true;
        }

        /// <inheritdoc />
        public bool TryGetRoom(RoomId roomId, out IRoomInstance room)
        {
            if (_rooms.TryGetValue(roomId, out RoomInstance concrete))
            {
                room = concrete;
                return true;
            }

            room = null;
            return false;
        }

        /// <inheritdoc />
        public bool TryGetRoomForPlayer(PlayerId playerId, out IRoomInstance room)
        {
            if (_playerToRoom.TryGetValue(playerId, out RoomId roomId) && _rooms.TryGetValue(roomId, out RoomInstance concrete))
            {
                room = concrete;
                return true;
            }

            room = null;
            return false;
        }

        /// <inheritdoc />
        public bool TryJoinRoom(RoomId roomId, SessionPlayer player)
        {
            if (_isDisposed || player == null || !player.Id.IsValid)
            {
                return false;
            }

            if (_playerToRoom.ContainsKey(player.Id))
            {
                return false;
            }

            if (!_rooms.TryGetValue(roomId, out RoomInstance room))
            {
                return false;
            }

            if (!room.TryAddPlayer(player))
            {
                return false;
            }

            _playerToRoom.Add(player.Id, roomId);
            OnPlayerJoinedRoom?.Invoke(room, player);
            return true;
        }

        /// <inheritdoc />
        public bool TryLeaveRoom(PlayerId playerId, out RoomId leftRoomId)
        {
            if (!_playerToRoom.TryGetValue(playerId, out leftRoomId))
            {
                leftRoomId = RoomId.Invalid;
                return false;
            }

            _playerToRoom.Remove(playerId);

            if (_rooms.TryGetValue(leftRoomId, out RoomInstance room) && room.TryRemovePlayer(playerId, out SessionPlayer removed))
            {
                OnPlayerLeftRoom?.Invoke(room, removed);
            }

            return true;
        }

        /// <inheritdoc />
        public int GetRoomIds(Span<RoomId> destination)
        {
            int written = 0;
            foreach (KeyValuePair<RoomId, RoomInstance> pair in _rooms)
            {
                if (written >= destination.Length)
                {
                    break;
                }

                destination[written++] = pair.Key;
            }

            return written;
        }

        /// <inheritdoc />
        public void TickAll(float deltaTime)
        {
            if (_isDisposed || _rooms.Count == 0)
            {
                return;
            }

            // Snapshot active rooms into a scratch list so rooms may destroy themselves during Tick without InvalidOperationException or GC.
            _tickScratch.Clear();
            foreach (KeyValuePair<RoomId, RoomInstance> pair in _rooms)
            {
                _tickScratch.Add(pair.Value);
            }

            for (int i = 0; i < _tickScratch.Count; i++)
            {
                RoomInstance room = _tickScratch[i];
                if (_rooms.ContainsKey(room.Id))
                {
                    room.Tick(deltaTime);
                }
            }

            _tickScratch.Clear();
        }

        /// <summary>
        /// Destroys all active rooms and disposes manager resources.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _tickScratch.Clear();
            foreach (KeyValuePair<RoomId, RoomInstance> pair in _rooms)
            {
                _tickScratch.Add(pair.Value);
            }

            for (int i = 0; i < _tickScratch.Count; i++)
            {
                DestroyRoom(_tickScratch[i].Id);
            }

            _tickScratch.Clear();
            _rooms.Clear();
            _playerToRoom.Clear();
        }

        private RoomId AllocateNextRoomId()
        {
            while (true)
            {
                uint candidateValue = _nextRoomIdValue++;
                if (_nextRoomIdValue == 0U)
                {
                    _nextRoomIdValue = 1U;
                }

                if (candidateValue == 0U)
                {
                    continue;
                }

                RoomId candidate = new RoomId(candidateValue);
                if (!_rooms.ContainsKey(candidate))
                {
                    return candidate;
                }
            }
        }
    }
}