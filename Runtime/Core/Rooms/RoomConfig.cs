using System;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Immutable configuration parameters used when creating a room instance.
    /// </summary>
    public sealed class RoomConfig
    {
        /// <summary>
        /// Gets the human-readable room name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the maximum number of concurrent players allowed in the room.
        /// </summary>
        public int MaxPlayers { get; }

        /// <summary>
        /// Gets a value indicating whether players are allowed to join while the room is already in <see cref="RoomState.InGame"/>.
        /// </summary>
        public bool AllowJoinInProgress { get; }

        /// <summary>
        /// Initializes a new <see cref="RoomConfig"/>.
        /// </summary>
        /// <param name="name">Room display name.</param>
        /// <param name="maxPlayers">Maximum player capacity (must be at least 1).</param>
        /// <param name="allowJoinInProgress">True to allow joining mid-match; false to allow joining only in Lobby.</param>
        public RoomConfig(string name, int maxPlayers, bool allowJoinInProgress = false)
        {
            if (maxPlayers < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxPlayers), "MaxPlayers must be at least 1.");
            }

            Name = string.IsNullOrWhiteSpace(name) ? "Room" : name;
            MaxPlayers = maxPlayers;
            AllowJoinInProgress = allowJoinInProgress;
        }
    }
}