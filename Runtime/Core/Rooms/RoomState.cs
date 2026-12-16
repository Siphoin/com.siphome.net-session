namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Lifecycle states of an isolated <see cref="IRoomInstance"/>.
    /// </summary>
    public enum RoomState
    {
        /// <summary>
        /// Room has been created or reset and is not yet open for players.
        /// </summary>
        Idle = 0,

        /// <summary>
        /// Room is open in lobby phase waiting for players to join and ready up.
        /// </summary>
        Lobby = 1,

        /// <summary>
        /// Room is waiting at the readiness barrier until all connected players finish loading.
        /// </summary>
        Loading = 2,

        /// <summary>
        /// Match or simulation is actively running inside this room.
        /// </summary>
        InGame = 3,

        /// <summary>
        /// Match has finished and results or rematch transition are pending.
        /// </summary>
        PostGame = 4
    }
}