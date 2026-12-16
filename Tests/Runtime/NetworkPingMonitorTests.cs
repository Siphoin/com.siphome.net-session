using NUnit.Framework;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Tests
{
    /// <summary>
    /// Unit tests verifying <see cref="NetworkPingMonitor"/> probe scheduling, echo measurement, and reset behavior.
    /// </summary>
    public sealed class NetworkPingMonitorTests
    {
        /// <summary>
        /// Verifies that connected client probes receive server echoes and update <see cref="NetworkPingMonitor.CurrentPingMs"/>.
        /// </summary>
        [Test]
        public void Tick_WhenClientActive_MeasuresRttAndResetsOnDisconnect()
        {
            RoomManager rooms = new RoomManager();
            LoopbackPacketTransport transport = new LoopbackPacketTransport(rooms);
            transport.SimulatedLocalSenderId = PlayerId.FromClientId(1UL);
            NetworkMessageBus bus = new NetworkMessageBus(transport, rooms);
            NetworkPingMonitor monitor = new NetworkPingMonitor(bus, 0.5f);

            Assert.IsFalse(monitor.HasValidPing);
            Assert.AreEqual(-1, monitor.CurrentPingMs);

            // Inactive (Host/Server/Disconnected) must not send probes
            monitor.Tick(1.0f, isClientActive: false);
            Assert.IsFalse(monitor.HasValidPing);

            // Active client probe triggers immediate echo over loopback
            monitor.Tick(0.6f, isClientActive: true);
            Assert.IsTrue(monitor.HasValidPing);
            Assert.GreaterOrEqual(monitor.CurrentPingMs, 0);

            monitor.Reset();
            Assert.IsFalse(monitor.HasValidPing);
            Assert.AreEqual(-1, monitor.CurrentPingMs);

            monitor.Dispose();
            bus.Dispose();
            rooms.Dispose();
        }
    }
}