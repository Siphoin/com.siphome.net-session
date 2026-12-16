using System;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Multi-room coordinator managing room creation, destruction, player-to-room routing, and per-room ticks.
    /// </summary>
    public interface IRoomService
    {
        /// <summary>
        /// Gets the number of currently active rooms.
        /// </summary>
        int RoomCount { get; }

        /// <summary>
        /// Raised after a new room is created.
        /// </summary>
        event Action<IRoomInstance> OnRoomCreated;

        /// <summary>
        /// Raised right before a room is destroyed and disposed.
        /// </summary>
        event Action<IRoomInstance> OnRoomDestroyed;

        /// <summary>
        /// Raised after a player joins a room as (room, player).
        /// </summary>
        event Action<IRoomInstance, ISessionPlayer> OnPlayerJoinedRoom;

        /// <summary>
        /// Raised after a player leaves a room as (room, player).
        /// </summary>
        event Action<IRoomInstance, ISessionPlayer> OnPlayerLeftRoom;

        /// <summary>
        /// Creates a new isolated room with the specified configuration.
        /// </summary>
        /// <param name="config">Room settings.</param>
        /// <param name="hostPlayerId">Optional host player identifier, or <see cref="PlayerId.Invalid"/>.</param>
        /// <returns>Created room instance.</returns>
        IRoomInstance CreateRoom(RoomConfig config, PlayerId hostPlayerId = default);

        /// <summary>
        /// Removes all remaining players from <paramref name="roomId"/> and disposes the room.
        /// </summary>
        /// <param name="roomId">Room identifier.</param>
        /// <returns>True if the room existed and was destroyed.</returns>
        bool DestroyRoom(RoomId roomId);

        /// <summary>
        /// Attempts to retrieve a room by its identifier.
        /// </summary>
        /// <param name="roomId">Room identifier.</param>
        /// <param name="room">Outputs the room if found.</param>
        /// <returns>True if found; otherwise false.</returns>
        bool TryGetRoom(RoomId roomId, out IRoomInstance room);

        /// <summary>
        /// Routes a player identifier to the room they currently occupy in O(1) time.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <param name="room">Outputs the player's current room if found.</param>
        /// <returns>True if the player belongs to an active room.</returns>
        bool TryGetRoomForPlayer(PlayerId playerId, out IRoomInstance room);

        /// <summary>
        /// Attempts to place <paramref name="player"/> into <paramref name="roomId"/>.
        /// Fails if the player is already inside another room or if the target room rejects entry.
        /// </summary>
        /// <param name="roomId">Target room identifier.</param>
        /// <param name="player">Player to admit.</param>
        /// <returns>True if joined successfully.</returns>
        bool TryJoinRoom(RoomId roomId, SessionPlayer player);

        /// <summary>
        /// Removes <paramref name="playerId"/> from whichever room they currently occupy.
        /// </summary>
        /// <param name="playerId">Player identifier.</param>
        /// <param name="leftRoomId">Outputs the room identifier the player was removed from.</param>
        /// <returns>True if the player was in a room and removed.</returns>
        bool TryLeaveRoom(PlayerId playerId, out RoomId leftRoomId);

        /// <summary>
        /// Copies all active room identifiers into <paramref name="destination"/> without allocations.
        /// </summary>
        /// <param name="destination">Caller-owned buffer.</param>
        /// <returns>Number of room identifiers written.</returns>
        int GetRoomIds(Span<RoomId> destination);

        /// <summary>
        /// Advances all active rooms by <paramref name="deltaTime"/> seconds.
        /// </summary>
        /// <param name="deltaTime">Elapsed time step in seconds.</param>
        void TickAll(float deltaTime);
    }
}