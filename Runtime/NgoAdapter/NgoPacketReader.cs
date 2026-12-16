using System;
using Siphome.NetSession.Core.Messaging;
using Unity.Netcode;

namespace Siphome.NetSession.NgoAdapter
{
    /// <summary>
    /// Reusable <see cref="IPacketReader"/> adapter wrapping an incoming NGO <see cref="FastBufferReader"/>.
    /// </summary>
    public sealed class NgoPacketReader : IPacketReader
    {
        private FastBufferReader _reader;
        private byte[] _byteScratch = new byte[256];

        /// <inheritdoc />
        public int RemainingBytes => _reader.Length - _reader.Position;

        /// <summary>
        /// Binds an incoming <see cref="FastBufferReader"/> for synchronous deserialization during the message callback.
        /// </summary>
        /// <param name="reader">Incoming NGO reader.</param>
        internal void Bind(FastBufferReader reader)
        {
            _reader = reader;
        }

        /// <inheritdoc />
        public byte ReadByte()
        {
            _reader.ReadByteSafe(out byte value);
            return value;
        }

        /// <inheritdoc />
        public bool ReadBool()
        {
            _reader.ReadValueSafe(out bool value);
            return value;
        }

        /// <inheritdoc />
        public short ReadInt16()
        {
            _reader.ReadValueSafe(out short value);
            return value;
        }

        /// <inheritdoc />
        public ushort ReadUInt16()
        {
            _reader.ReadValueSafe(out ushort value);
            return value;
        }

        /// <inheritdoc />
        public int ReadInt32()
        {
            _reader.ReadValueSafe(out int value);
            return value;
        }

        /// <inheritdoc />
        public uint ReadUInt32()
        {
            _reader.ReadValueSafe(out uint value);
            return value;
        }

        /// <inheritdoc />
        public long ReadInt64()
        {
            _reader.ReadValueSafe(out long value);
            return value;
        }

        /// <inheritdoc />
        public ulong ReadUInt64()
        {
            _reader.ReadValueSafe(out ulong value);
            return value;
        }

        /// <inheritdoc />
        public float ReadSingle()
        {
            _reader.ReadValueSafe(out float value);
            return value;
        }

        /// <inheritdoc />
        public double ReadDouble()
        {
            _reader.ReadValueSafe(out double value);
            return value;
        }

        /// <inheritdoc />
        public string ReadString()
        {
            _reader.ReadValueSafe(out bool hasValue);
            if (!hasValue)
            {
                return null;
            }

            _reader.ReadValueSafe(out string value, false);
            return value;
        }

        /// <inheritdoc />
        public int ReadBytes(Span<byte> destination)
        {
            _reader.ReadValueSafe(out int length);
            if (length <= 0)
            {
                return 0;
            }

            if (_byteScratch.Length < length)
            {
                _byteScratch = new byte[length];
            }

            _reader.ReadBytesSafe(ref _byteScratch, length, 0);
            new ReadOnlySpan<byte>(_byteScratch, 0, length).CopyTo(destination);
            return length;
        }
    }
}