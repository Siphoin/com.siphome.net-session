using NUnit.Framework;
using Siphome.NetSession.Core.Data;

namespace Siphome.NetSession.Tests
{
    /// <summary>
    /// Unit tests verifying <see cref="CustomDataContainer"/> behavior for structs and classes.
    /// </summary>
    public sealed class CustomDataContainerTests
    {
        private struct TeamStats
        {
            public int TeamIndex;
            public float Gold;
        }

        private sealed class FactionConfig
        {
            public string FactionName;
        }

        /// <summary>
        /// Verifies storing, overwriting, and reading both value types and reference types.
        /// </summary>
        [Test]
        public void SetAndTryGet_SupportsStructsAndReferenceTypes()
        {
            CustomDataContainer container = new CustomDataContainer();

            container.Set(new TeamStats { TeamIndex = 2, Gold = 500f });
            container.Set(new FactionConfig { FactionName = "Terran" });

            Assert.IsTrue(container.TryGet(out TeamStats stats));
            Assert.AreEqual(2, stats.TeamIndex);
            Assert.AreEqual(500f, stats.Gold);

            container.Set(new TeamStats { TeamIndex = 3, Gold = 750f });
            Assert.IsTrue(container.TryGet(out TeamStats updated));
            Assert.AreEqual(3, updated.TeamIndex);
            Assert.AreEqual(750f, updated.Gold);

            Assert.IsTrue(container.TryGet(out FactionConfig faction));
            Assert.AreEqual("Terran", faction.FactionName);
        }

        /// <summary>
        /// Verifies lazy creation via <see cref="CustomDataContainer.GetOrCreate{T}"/> and removal.
        /// </summary>
        [Test]
        public void GetOrCreate_And_Remove_WorkCorrectly()
        {
            CustomDataContainer container = new CustomDataContainer();
            int factoryCalls = 0;

            FactionConfig first = container.GetOrCreate(() =>
            {
                factoryCalls++;
                return new FactionConfig { FactionName = "Orc" };
            });

            FactionConfig second = container.GetOrCreate(() =>
            {
                factoryCalls++;
                return new FactionConfig { FactionName = "Human" };
            });

            Assert.AreEqual(1, factoryCalls);
            Assert.AreSame(first, second);
            Assert.IsTrue(container.Remove<FactionConfig>());
            Assert.IsFalse(container.Contains<FactionConfig>());
        }
    }
}