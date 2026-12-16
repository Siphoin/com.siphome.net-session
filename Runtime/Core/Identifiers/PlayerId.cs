using System;

namespace Siphome.NetSession.Core
{
    /// <summary>
    /// Immutable identifier representing a connected player or transport client.
    /// </summary>
    public readonly struct PlayerId : IEquatable<PlayerId>
    {
        // Offset by +1 internally so default(PlayerId) (0) represents Invalid,
        // while NGO's Host/ServerClientId (0) remains a valid PlayerId.
        private readonly ulong _encodedValue;

        /// <summary>
        /// Sentinel value representing an unassigned or invalid player identifier.
        /// </summary>
        public static readonly PlayerId Invalid = default;

        private PlayerId(ulong encodedValue)
        {
            _encodedValue = encodedValue;
        }

        /// <summary>
        /// Gets a value indicating whether this identifier refers to a valid player.
        /// </summary>
        public bool IsValid => _encodedValue != 0UL;

        /// <summary>
        /// Gets the underlying raw transport client identifier.
        /// </summary>
        public ulong Value
        {
            get
            {
                if (_encodedValue == 0UL)
                {
                    throw new InvalidOperationException("Cannot read Value from an invalid PlayerId.");
                }

                return _encodedValue - 1UL;
            }
        }

        /// <summary>
        /// Creates a <see cref="PlayerId"/> from a raw transport client identifier.
        /// </summary>
        /// <param name="clientId">Raw client identifier (e.g. NGO ClientId, including 0 for Host).</param>
        /// <returns>Valid <see cref="PlayerId"/> wrapping <paramref name="clientId"/>.</returns>
        public static PlayerId FromClientId(ulong clientId)
        {
            if (clientId == ulong.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(clientId), "ulong.MaxValue is reserved and cannot be used as a PlayerId.");
            }

            return new PlayerId(clientId + 1UL);
        }

        /// <summary>
        /// Attempts to retrieve the raw client identifier without throwing if invalid.
        /// </summary>
        /// <param name="clientId">Outputs the raw client identifier when valid.</param>
        /// <returns>True if valid; otherwise false.</returns>
        public bool TryGetValue(out ulong clientId)
        {
            if (_encodedValue == 0UL)
            {
                clientId = 0UL;
                return false;
            }

            clientId = _encodedValue - 1UL;
            return true;
        }

        /// <summary>
        /// Determines whether this identifier equals another <see cref="PlayerId"/>.
        /// </summary>
        /// <param name="other">Identifier to compare against.</param>
        /// <returns>True if both identifiers are equal.</returns>
        public bool Equals(PlayerId other)
        {
            return _encodedValue == other._encodedValue;
        }

        /// <summary>
        /// Determines whether this identifier equals an arbitrary object.
        /// </summary>
        /// <param name="obj">Object to compare against.</param>
        /// <returns>True if <paramref name="obj"/> is an equal <see cref="PlayerId"/>.</returns>
        public override bool Equals(object obj)
        {
            return obj is PlayerId other && Equals(other);
        }

        /// <summary>
        /// Returns a hash code for this player identifier.
        /// </summary>
        /// <returns>32-bit hash code.</returns>
        public override int GetHashCode()
        {
            return _encodedValue.GetHashCode();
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
        /// Checks equality between two <see cref="PlayerId"/> values.
        /// </summary>
        /// <param name="left">Left operand.</param>
        /// <param name="right">Right operand.</param>
        /// <returns>True if equal.</returns>
        public static bool operator ==(PlayerId left, PlayerId right)
        {
            return left._encodedValue == right._encodedValue;
        }

        /// <summary>
        /// Checks inequality between two <see cref="PlayerId"/> values.
        /// </summary>
        /// <param name="left">Left operand.</param>
        /// <param name="right">Right operand.</param>
        /// <returns>True if not equal.</returns>
        public static bool operator !=(PlayerId left, PlayerId right)
        {
            return left._encodedValue != right._encodedValue;
        }
    }
}