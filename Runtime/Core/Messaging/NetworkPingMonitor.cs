using System;
using System.Diagnostics;

namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Zero-allocation client-to-server RTT (ping) monitor operating over <see cref="INetworkMessageBus"/>.
    /// </summary>
    public sealed class NetworkPingMonitor : IDisposable
    {
        private struct PingEchoRequestMsg : INetworkMessage
        {
            public uint Sequence;
            public long ClientTimestampTicks;

            public void Serialize(IPacketWriter writer)
            {
                writer.WriteUInt32(Sequence);
                writer.WriteInt64(ClientTimestampTicks);
            }

            public void Deserialize(IPacketReader reader)
            {
                Sequence = reader.ReadUInt32();
                ClientTimestampTicks = reader.ReadInt64();
            }
        }

        private struct PingEchoResponseMsg : INetworkMessage
        {
            public uint Sequence;
            public long ClientTimestampTicks;

            public void Serialize(IPacketWriter writer)
            {
                writer.WriteUInt32(Sequence);
                writer.WriteInt64(ClientTimestampTicks);
            }

            public void Deserialize(IPacketReader reader)
            {
                Sequence = reader.ReadUInt32();
                ClientTimestampTicks = reader.ReadInt64();
            }
        }

        private const float DefaultProbeIntervalSeconds = 1.0f;
        private const float SmoothingFactor = 0.25f;
        private static readonly double TicksToMilliseconds = 1000.0 / Stopwatch.Frequency;

        private readonly INetworkMessageBus _messageBus;
        private readonly float _probeIntervalSeconds;
        private float _elapsedSinceProbe;
        private float _smoothedPingMs;
        private uint _lastSentSequence;
        private uint _lastAckedSequence;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new <see cref="NetworkPingMonitor"/> bound to <paramref name="messageBus"/>.
        /// </summary>
        /// <param name="messageBus">Message bus used to send and receive ping probes.</param>
        /// <param name="probeIntervalSeconds">Interval between automatic client probes in seconds.</param>
        public NetworkPingMonitor(INetworkMessageBus messageBus, float probeIntervalSeconds = DefaultProbeIntervalSeconds)
        {
            _messageBus = messageBus ?? throw new ArgumentNullException(nameof(messageBus));
            _probeIntervalSeconds = probeIntervalSeconds > 0.05f ? probeIntervalSeconds : DefaultProbeIntervalSeconds;
            CurrentPingMs = -1;

            _messageBus.Registry.Register<PingEchoRequestMsg>();
            _messageBus.Registry.Register<PingEchoResponseMsg>();
            _messageBus.SubscribeServerSession<PingEchoRequestMsg>(HandleServerPingRequest);
            _messageBus.SubscribeClient<PingEchoResponseMsg>(HandleClientPingResponse);
        }

        /// <summary>Gets a value indicating whether at least one valid RTT sample has been measured.</summary>
        public bool HasValidPing { get; private set; }

        /// <summary>Gets the smoothed round-trip time in milliseconds, or -1 if unavailable.</summary>
        public int CurrentPingMs { get; private set; }

        /// <summary>Raised when <see cref="CurrentPingMs"/> changes on a client.</summary>
        public event Action<int> OnPingUpdated;

        /// <summary>
        /// Advances probe scheduling when running as a connected pure client.
        /// </summary>
        /// <param name="deltaTime">Elapsed time step in seconds.</param>
        /// <param name="isClientActive">True only when the session is a connected pure client.</param>
        public void Tick(float deltaTime, bool isClientActive)
        {
            if (_isDisposed || !isClientActive)
            {
                return;
            }

            _elapsedSinceProbe += deltaTime;
            if (_elapsedSinceProbe >= _probeIntervalSeconds)
            {
                _elapsedSinceProbe = 0f;
                SendPingNow();
            }
        }

        /// <summary>
        /// Immediately transmits an unreliable ping probe to the server.
        /// </summary>
        public void SendPingNow()
        {
            if (_isDisposed)
            {
                return;
            }

            _lastSentSequence++;
            _messageBus.SendToServer(
                new PingEchoRequestMsg
                {
                    Sequence = _lastSentSequence,
                    ClientTimestampTicks = Stopwatch.GetTimestamp()
                },
                PacketDelivery.Unreliable);
        }

        /// <summary>
        /// Clears cached ping state (e.g. on disconnect).
        /// </summary>
        public void Reset()
        {
            _elapsedSinceProbe = 0f;
            _smoothedPingMs = 0f;
            HasValidPing = false;
            if (CurrentPingMs != -1)
            {
                CurrentPingMs = -1;
                OnPingUpdated?.Invoke(-1);
            }
        }

        /// <summary>
        /// Detaches message handlers from the bus.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _messageBus.UnsubscribeServerSession<PingEchoRequestMsg>(HandleServerPingRequest);
            _messageBus.UnsubscribeClient<PingEchoResponseMsg>(HandleClientPingResponse);
        }

        private void HandleServerPingRequest(PlayerId senderId, in PingEchoRequestMsg request)
        {
            if (_isDisposed || !senderId.IsValid)
            {
                return;
            }

            _messageBus.SendToPlayer(
                senderId,
                new PingEchoResponseMsg
                {
                    Sequence = request.Sequence,
                    ClientTimestampTicks = request.ClientTimestampTicks
                },
                PacketDelivery.Unreliable);
        }

        private void HandleClientPingResponse(in PingEchoResponseMsg response)
        {
            if (_isDisposed || response.Sequence <= _lastAckedSequence || response.Sequence > _lastSentSequence)
            {
                return;
            }

            _lastAckedSequence = response.Sequence;

            double rawMs = (Stopwatch.GetTimestamp() - response.ClientTimestampTicks) * TicksToMilliseconds;
            if (rawMs < 0.0)
            {
                rawMs = 0.0;
            }
            else if (rawMs > 60000.0)
            {
                rawMs = 60000.0;
            }

            float sample = (float)rawMs;
            if (!HasValidPing)
            {
                _smoothedPingMs = sample;
                HasValidPing = true;
            }
            else
            {
                _smoothedPingMs += SmoothingFactor * (sample - _smoothedPingMs);
            }

            int roundedMs = (int)Math.Round(_smoothedPingMs);
            if (roundedMs != CurrentPingMs)
            {
                CurrentPingMs = roundedMs;
                OnPingUpdated?.Invoke(roundedMs);
            }
        }
    }
}