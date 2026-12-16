using NUnit.Framework;
using Siphome.NetSession.Core.Session;

namespace Siphome.NetSession.Tests
{
    /// <summary>
    /// Unit tests verifying <see cref="ServerLaunchConfig"/> CLI parsing and Editor/Player auto-start guards.
    /// </summary>
    public sealed class ServerLaunchConfigTests
    {
        /// <summary>
        /// Verifies that Editor batchmode (such as CI Test Runner) does not auto-start without an explicit flag.
        /// </summary>
        [Test]
        public void Parse_EditorBatchModeWithoutFlag_DoesNotAutoStart()
        {
            ServerLaunchConfig config = ServerLaunchConfig.Parse(new[] { "-batchmode" }, false, true, true);
            Assert.IsFalse(config.ShouldAutoStart);
        }

        /// <summary>
        /// Verifies that standalone Dedicated Server builds or batchmode players auto-start and parse overrides.
        /// </summary>
        [Test]
        public void Parse_StandaloneServerWithArgs_ParsesOverrides()
        {
            string[] args = { "-port", "8888", "-bind", "127.0.0.1", "-tickRate", "30", "-autoRooms", "3", "-roomName", "Ranked", "-maxPlayers", "6", "-allowJoinInProgress" };
            ServerLaunchConfig config = ServerLaunchConfig.Parse(args, true, true, false);

            Assert.IsTrue(config.ShouldAutoStart);
            Assert.AreEqual(8888, config.Port);
            Assert.AreEqual("127.0.0.1", config.BindAddress);
            Assert.AreEqual(30, config.TickRate);
            Assert.AreEqual(3, config.AutoCreateRooms);
            Assert.AreEqual("Ranked", config.DefaultRoomName);
            Assert.AreEqual(6, config.DefaultMaxPlayers);
            Assert.IsTrue(config.AllowJoinInProgress);
        }
    }
}