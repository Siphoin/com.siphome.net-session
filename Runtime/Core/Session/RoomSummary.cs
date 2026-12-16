using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Core.Session
{
    /// <summary>
    /// Lightweight lobby listing snapshot describing an available room.
    /// </summary>
    public readonly struct RoomSummary
    {
        /// <summary>
        /// Initializes a new <see cref="RoomSummary"/>.
        /// </summary>
        /// <param name="roomId">Room identifier.</param>
        /// <param name="name">Room display name.</param>
        /// <param name="currentPlayers">Occupied player slots.</param>
        /// <param name="maxPlayers">Maximum player capacity.</param>
        /// <param name="state">Current lifecycle state.</param>
        /// <param name="address">Optional direct connection address.</param>
        /// <param name="port">Optional direct connection port.</param>
        public RoomSummary(RoomId roomId, string name, int currentPlayers, int maxPlayers, RoomState state, string address = "", ushort port = 0)
        {
            RoomId = roomId;
            Name = name;
            CurrentPlayers = currentPlayers;
            MaxPlayers = maxPlayers;
            State = state;
            Address = address;
            Port = port;
        }

        /// <summary>
        /// Gets the room identifier.
        /// </summary>
        public RoomId RoomId { get; }

        /// <summary>
        /// Gets the room display name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the number of currently joined players.
        /// </summary>
        public int CurrentPlayers { get; }

        /// <summary>
        /// Gets the maximum capacity of the room.
        /// </summary>
        public int MaxPlayers { get; }

        /// <summary>
        /// Gets the current room state.
        /// </summary>
        public RoomState State { get; }

        /// <summary>
        /// Gets the server address associated with this lobby entry.
        /// </summary>
        public string Address { get; }

        /// <summary>
        /// Gets the server port associated with this lobby entry.
        /// </summary>
        public ushort Port { get; }
    }
}