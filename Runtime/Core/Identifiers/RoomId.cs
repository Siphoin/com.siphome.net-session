using System;

namespace Siphome.NetSession.Core
{
    /// <summary>
    /// Immutable identifier representing a room instance on a server or host.
    /// </summary>
    public readonly struct RoomId : IEquatable<RoomId>
    {
        /// <summary>
        /// Sentinel value representing an unassigned or invalid room identifier.
        /// </summary>
        public static readonly RoomId Invalid = default;

        /// <summary>
        /// Initializes a new <see cref="RoomId"/>.
        /// </summary>
        /// <param name="value">Non-zero numeric room identifier.</param>
        public RoomId(uint value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets the underlying numeric room identifier (0 indicates invalid).
        /// </summary>
        public uint Value { get; }

        /// <summary>
        /// Gets a value indicating whether this identifier refers to a valid room.
        /// </summary>
        public bool IsValid => Value != 0U;

        /// <summary>
        /// Determines whether this identifier equals another <see cref="RoomId"/>.
        /// </summary>
        /// <param name="other">Identifier to compare against.</param>
        /// <returns>True if equal.</returns>
        public bool Equals(RoomId other)
        {
            return Value == other.Value;
        }

        /// <summary>
        /// Determines whether this identifier equals an arbitrary object.
        /// </summary>
        /// <param name="obj">Object to compare against.</param>
        /// <returns>True if <paramref name="obj"/> is an equal <see cref="RoomId"/>.</returns>
        public override bool Equals(object obj)
        {
            return obj is RoomId other && Equals(other);
        }

        /// <summary>
        /// Returns a hash code for this room identifier.
        /// </summary>
        /// <returns>32-bit hash code.</returns>
        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        /// <summary>
        /// Returns a human-readable representation of this identifier.
        /// </summary>
        /// <returns>Formatted identifier string.</returns>
        public override string ToString()
        {
            return IsValid ? Value.ToString() : "Invalid";
        }

        /// <summary>
        /// Checks equality between two <see cref="RoomId"/> values.
        /// </summary>
        /// <param name="left">Left operand.</param>
        /// <param name="right">Right operand.</param>
        /// <returns>True if equal.</returns>
        public static bool operator ==(RoomId left, RoomId right)
        {
            return left.Value == right.Value;
        }

        /// <summary>
        /// Checks inequality between two <see cref="RoomId"/> values.
        /// </summary>
        /// <param name="left">Left operand.</param>
        /// <param name="right">Right operand.</param>
        /// <returns>True if not equal.</returns>
        public static bool operator !=(RoomId left, RoomId right)
        {
            return left.Value != right.Value;
        }
    }
}