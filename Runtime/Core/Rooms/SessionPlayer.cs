using System;
using Siphome.NetSession.Core.Data;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Mutable runtime model of a player inside a room, storing readiness flags and arbitrary custom data.
    /// </summary>
    public sealed class SessionPlayer : ISessionPlayer
    {
        private readonly CustomDataContainer _customData;

        /// <summary>
        /// Initializes a new <see cref="SessionPlayer"/>.
        /// </summary>
        /// <param name="id">Valid player identifier.</param>
        /// <param name="displayName">Display name.</param>
        /// <param name="isHost">True if this player acts as host.</param>
        public SessionPlayer(PlayerId id, string displayName, bool isHost = false)
        {
            if (!id.IsValid)
            {
                throw new ArgumentException("PlayerId must be valid.", nameof(id));
            }

            Id = id;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? $"Player_{id}" : displayName;
            IsHost = isHost;
            _customData = new CustomDataContainer();
        }

        /// <inheritdoc />
        public PlayerId Id { get; }

        /// <inheritdoc />
        public string DisplayName { get; set; }

        /// <inheritdoc />
        public bool IsHost { get; internal set; }

        /// <inheritdoc />
        public bool IsLobbyReady { get; internal set; }
        
        /// <inheritdoc />
        public bool IsLoaded { get; internal set; }

        /// <inheritdoc />
        public ICustomDataContainer CustomData => _customData;
    }
}