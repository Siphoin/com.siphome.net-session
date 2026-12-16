using Siphome.NetSession.Core.Data;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Read-only view of a player participating in a network session and room.
    /// </summary>
    public interface ISessionPlayer
    {
        /// <summary>
        /// Gets the unique transport-backed identifier of this player.
        /// </summary>
        PlayerId Id { get; }

        /// <summary>
        /// Gets the player's display name.
        /// </summary>
        string DisplayName { get; }

        /// <summary>
        /// Gets a value indicating whether this player is the current host of the room.
        /// </summary>
        bool IsHost { get; }

        /// <summary>
        /// Gets a value indicating whether this player marked ready in the lobby.
        /// </summary>
        bool IsLobbyReady { get; }

        /// <summary>
        /// Gets a value indicating whether this player has passed the current loading barrier.
        /// </summary>
        bool IsLoaded { get; }

        /// <summary>
        /// Gets the per-player custom data container for game-specific state.
        /// </summary>
        ICustomDataContainer CustomData { get; }
    }
}