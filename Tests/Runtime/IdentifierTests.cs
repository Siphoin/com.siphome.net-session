using System;
using NUnit.Framework;
using Siphome.NetSession.Core;

namespace Siphome.NetSession.Tests
{
    /// <summary>
    /// Unit tests verifying <see cref="PlayerId"/> and <see cref="RoomId"/> invariants.
    /// </summary>
    public sealed class IdentifierTests
    {
        /// <summary>
        /// Verifies that default(PlayerId) is invalid while NGO Host client ID 0 is valid.
        /// </summary>
        [Test]
        public void PlayerId_DefaultIsInvalid_WhileClientZeroIsValidHost()
        {
            PlayerId defaultId = default;
            PlayerId hostId = PlayerId.FromClientId(0UL);

            Assert.IsFalse(defaultId.IsValid);
            Assert.IsFalse(defaultId.TryGetValue(out _));
            Assert.Throws<InvalidOperationException>(() => _ = defaultId.Value);

            Assert.IsTrue(hostId.IsValid);
            Assert.AreEqual(0UL, hostId.Value);
            Assert.AreNotEqual(defaultId, hostId);
        }

        /// <summary>
        /// Verifies that passing reserved ulong.MaxValue throws an out-of-range exception.
        /// </summary>
        [Test]
        public void PlayerId_MaxUlongThrows()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => PlayerId.FromClientId(ulong.MaxValue));
        }

        /// <summary>
        /// Verifies <see cref="RoomId"/> validity and value-based equality.
        /// </summary>
        [Test]
        public void RoomId_DefaultIsInvalid_ValidIdsCompareByValue()
        {
            RoomId invalid = default;
            RoomId roomA = new RoomId(42U);
            RoomId roomB = new RoomId(42U);
            RoomId roomC = new RoomId(7U);

            Assert.IsFalse(invalid.IsValid);
            Assert.IsTrue(roomA.IsValid);
            Assert.AreEqual(roomA, roomB);
            Assert.AreEqual(roomA.GetHashCode(), roomB.GetHashCode());
            Assert.AreNotEqual(roomA, roomC);
        }
    }
}