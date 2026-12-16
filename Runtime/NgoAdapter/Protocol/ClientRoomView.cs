using System;
using System.Collections.Generic;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.NgoAdapter.Protocol
{
    /// <summary>
    /// Client-side synchronized view of a player inside the locally joined room.
    /// </summary>
    public sealed class ClientRoomPlayerInfo
    {
        /// <summary>Gets the player identifier.</summary>
        public PlayerId Id { get; internal set; }

        /// <summary>Gets the player display name.</summary>
        public string DisplayName { get; internal set; }

        /// <summary>Gets a value indicating whether this player is the room host.</summary>
        public bool IsHost { get; internal set; }

        /// <summary>Gets a value indicating whether this player is lobby-ready.</summary>
        public bool IsLobbyReady { get; internal set; }

        /// <summary>Gets a value indicating whether this player completed loading at the barrier.</summary>
        public bool IsLoaded { get; internal set; }
    }

    /// <summary>
    /// Client-side mirror of the room the local player currently occupies, driven by server protocol snapshots.
    /// </summary>
    public sealed class ClientRoomView
    {
        private readonly List<ClientRoomPlayerInfo> _players = new List<ClientRoomPlayerInfo>(16);
        private readonly Dictionary<PlayerId, ClientRoomPlayerInfo> _playerLookup = new Dictionary<PlayerId, ClientRoomPlayerInfo>(16);

        /// <summary>Gets a value indicating whether the local client is currently inside a room.</summary>
        public bool IsInRoom => RoomId.IsValid;

        /// <summary>Gets the current room identifier.</summary>
        public RoomId RoomId { get; private set; }

        /// <summary>Gets the current room display name.</summary>
        public string RoomName { get; private set; }

        /// <summary>Gets the maximum capacity of the current room.</summary>
        public int MaxPlayers { get; private set; }

        /// <summary>Gets the current synchronized <see cref="RoomState"/>.</summary>
        public RoomState State { get; private set; }

        /// <summary>Gets the host player identifier, or <see cref="PlayerId.Invalid"/>.</summary>
        public PlayerId HostPlayerId { get; private set; }

        /// <summary>Gets a read-only list of players currently visible in the room.</summary>
        public IReadOnlyList<ClientRoomPlayerInfo> Players => _players;

        /// <summary>Raised when the local client joins a room.</summary>
        public event Action<RoomId> OnJoinedRoom;

        /// <summary>Raised when the local client leaves or is removed from the room.</summary>
        public event Action<RoomId> OnLeftRoom;

        /// <summary>Raised when the synchronized room state changes as (previousState, newState).</summary>
        public event Action<RoomState, RoomState> OnStateChanged;

        /// <summary>Raised when a player joins or updates their readiness state.</summary>
        public event Action<ClientRoomPlayerInfo> OnPlayerUpdated;

        /// <summary>Raised when a player is removed from the room.</summary>
        public event Action<PlayerId> OnPlayerRemoved;

        internal void ApplyJoined(in RoomJoinedResponseMsg msg)
        {
            ClearInternal(raiseLeftEvent: false);
            RoomId = new RoomId(msg.RoomIdValue);
            RoomName = msg.RoomName;
            MaxPlayers = msg.MaxPlayers;
            State = (RoomState)msg.RoomStateByte;
            HostPlayerId = msg.HasHost ? PlayerId.FromClientId(msg.HostPlayerIdRaw) : PlayerId.Invalid;
            OnJoinedRoom?.Invoke(RoomId);
        }

        internal void ApplyStateChanged(in RoomStateChangedMsg msg)
        {
            if (!RoomId.IsValid || msg.RoomIdValue != RoomId.Value)
            {
                return;
            }

            RoomState previous = State;
            State = (RoomState)msg.NewStateByte;
            OnStateChanged?.Invoke(previous, State);
        }

        internal void ApplyPlayerSnapshot(in RoomPlayerSnapshotMsg msg)
        {
            if (!RoomId.IsValid || msg.RoomIdValue != RoomId.Value)
            {
                return;
            }

            PlayerId pid = PlayerId.FromClientId(msg.PlayerIdRaw);
            if (!_playerLookup.TryGetValue(pid, out ClientRoomPlayerInfo info))
            {
                info = new ClientRoomPlayerInfo { Id = pid };
                _playerLookup.Add(pid, info);
                _players.Add(info);
            }

            info.DisplayName = msg.DisplayName;
            info.IsHost = msg.IsHost;
            info.IsLobbyReady = msg.IsLobbyReady;
            info.IsLoaded = msg.IsLoaded;

            if (msg.IsHost)
            {
                HostPlayerId = pid;
            }

            OnPlayerUpdated?.Invoke(info);
        }

        internal void ApplyPlayerRemoved(in RoomPlayerRemovedMsg msg, PlayerId localPlayerId)
        {
            if (!RoomId.IsValid || msg.RoomIdValue != RoomId.Value)
            {
                return;
            }

            PlayerId pid = PlayerId.FromClientId(msg.PlayerIdRaw);
            if (localPlayerId.IsValid && pid == localPlayerId)
            {
                Clear();
                return;
            }

            if (_playerLookup.TryGetValue(pid, out ClientRoomPlayerInfo info))
            {
                _playerLookup.Remove(pid);
                _players.Remove(info);
                OnPlayerRemoved?.Invoke(pid);
            }
        }

        internal void Clear()
        {
            ClearInternal(raiseLeftEvent: true);
        }

        private void ClearInternal(bool raiseLeftEvent)
        {
            RoomId previousId = RoomId;
            RoomId = RoomId.Invalid;
            RoomName = null;
            MaxPlayers = 0;
            State = RoomState.Idle;
            HostPlayerId = PlayerId.Invalid;
            _players.Clear();
            _playerLookup.Clear();

            if (raiseLeftEvent && previousId.IsValid)
            {
                OnLeftRoom?.Invoke(previousId);
            }
        }
    }
}