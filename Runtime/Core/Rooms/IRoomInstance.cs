using System;
using Siphome.NetSession.Core.Data;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Represents a single isolated room with its own players, state machine, custom data, and scoped objects.
    /// </summary>
    public interface IRoomInstance
    {
        /// <summary>
        /// Gets the unique identifier of this room.
        /// </summary>
        RoomId Id { get; }

        /// <summary>
        /// Gets the configuration used to create this room.
        /// </summary>
        RoomConfig Config { get; }

        /// <summary>
        /// Gets the current lifecycle state of this room.
        /// </summary>
        RoomState State { get; }

        /// <summary>
        /// Gets the elapsed time in seconds since entering the current <see cref="State"/>.
        /// </summary>
        float StateElapsedTime { get; }

        /// <summary>
        /// Gets the host player identifier, or <see cref="PlayerId.Invalid"/> on a dedicated server with no host player.
        /// </summary>
        PlayerId HostPlayerId { get; }

        /// <summary>
        /// Gets the number of players currently inside this room.
        /// </summary>
        int PlayerCount { get; }

        /// <summary>
        /// Gets the per-room custom data container for game-specific metadata or state.
        /// </summary>
        ICustomDataContainer CustomData { get; }

        /// <summary>
        /// Gets the isolated object scope belonging exclusively to this room.
        /// </summary>
        IRoomObjectContainer Objects { get; }

        /// <summary>
        /// Raised whenever the room transitions between states as (previousState, nextState).
        /// </summary>
        event Action<RoomState, RoomState> OnStateChanged;

        /// <summary>
        /// Raised when a player joins this room.
        /// </summary>
        event Action<ISessionPlayer> OnPlayerJoined;

        /// <summary>
        /// Raised when a player leaves or is removed from this room.
        /// </summary>
        event Action<ISessionPlayer> OnPlayerLeft;

        /// <summary>
        /// Checks whether <paramref name="playerId"/> is currently in this room.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <returns>True if present; otherwise false.</returns>
        bool ContainsPlayer(PlayerId playerId);

        /// <summary>
        /// Attempts to retrieve the read-only player view for <paramref name="playerId"/>.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <param name="player">Outputs the player if present.</param>
        /// <returns>True if found; otherwise false.</returns>
        bool TryGetPlayer(PlayerId playerId, out ISessionPlayer player);

        /// <summary>
        /// Copies all active player identifiers in this room into <paramref name="destination"/> without allocations.
        /// </summary>
        /// <param name="destination">Caller-owned buffer.</param>
        /// <returns>Number of player identifiers written.</returns>
        int GetPlayerIds(Span<PlayerId> destination);

        /// <summary>
        /// Checks whether all players in this room have marked lobby-ready.
        /// </summary>
        /// <returns>True if at least one player is present and every player is lobby-ready.</returns>
        bool AreAllPlayersLobbyReady();

        /// <summary>
        /// Opens the room from <see cref="RoomState.Idle"/> to <see cref="RoomState.Lobby"/>.
        /// </summary>
        /// <returns>True if transitioned.</returns>
        bool OpenLobby();

        /// <summary>
        /// Updates a player's lobby readiness flag while in <see cref="RoomState.Lobby"/>.
        /// </summary>
        /// <param name="playerId">Target player identifier.</param>
        /// <param name="isReady">New lobby-ready state.</param>
        /// <returns>True if updated; otherwise false.</returns>
        bool SetPlayerLobbyReady(PlayerId playerId, bool isReady);

        /// <summary>
        /// Transitions from <see cref="RoomState.Lobby"/> to <see cref="RoomState.Loading"/> and arms the readiness barrier.
        /// </summary>
        /// <returns>True if transitioned.</returns>
        bool BeginLoading();

        /// <summary>
        /// Reports that <paramref name="playerId"/> has finished loading. Transitions to <see cref="RoomState.InGame"/> once all players report.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <returns>True if accepted by the loading barrier.</returns>
        bool MarkPlayerLoaded(PlayerId playerId);

        /// <summary>
        /// Forces the loading barrier to complete immediately and enters <see cref="RoomState.InGame"/>.
        /// </summary>
        /// <returns>True if forced from <see cref="RoomState.Loading"/>.</returns>
        bool ForceCompleteLoading();

        /// <summary>
        /// Transitions from <see cref="RoomState.InGame"/> to <see cref="RoomState.PostGame"/>.
        /// </summary>
        /// <returns>True if transitioned.</returns>
        bool EndGame();

        /// <summary>
        /// Transitions from <see cref="RoomState.PostGame"/> back to <see cref="RoomState.Lobby"/> and resets readiness flags.
        /// </summary>
        /// <returns>True if transitioned.</returns>
        bool ReturnToLobby();

        /// <summary>
        /// Resets the room back to <see cref="RoomState.Idle"/> and clears readiness flags.
        /// </summary>
        void ResetToIdle();
    }
}