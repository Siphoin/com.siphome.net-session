using System;
using Siphome.NetSession.Core.Messaging;
using Unity.Collections;
using Unity.Netcode;

namespace Siphome.NetSession.NgoAdapter
{
    /// <summary>
    /// Reusable zero-GC <see cref="IPacketWriter"/> backed by an NGO <see cref="FastBufferWriter"/>.
    /// </summary>
    public sealed class NgoPacketWriter : IPacketWriter, IDisposable
    {
        private FastBufferWriter _writer;
        private byte[] _byteScratch;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new <see cref="NgoPacketWriter"/> with persistent native buffer backing.
        /// </summary>
        /// <param name="initialCapacity">Initial capacity in bytes.</param>
        /// <param name="maxCapacity">Maximum auto-growth capacity in bytes.</param>
        public NgoPacketWriter(int initialCapacity = 2048, int maxCapacity = 1048576)
        {
            _writer = new FastBufferWriter(initialCapacity, Allocator.Persistent, maxCapacity);
            _byteScratch = new byte[256];
        }

        /// <inheritdoc />
        public int Length => _writer.Length;

        /// <summary>
        /// Gets the underlying <see cref="FastBufferWriter"/> for submission to NGO.
        /// </summary>
        internal FastBufferWriter Buffer => _writer;

        /// <summary>
        /// Resets write cursor and length to zero without releasing the underlying allocation.
        /// </summary>
        public void Reset()
        {
            _writer.Seek(0);
            _writer.Truncate(0);
        }

        /// <summary>
        /// Overwrites a single byte at <paramref name="offset"/> and restores the write cursor to the end of the stream.
        /// </summary>
        /// <param name="offset">Zero-based byte offset within current length.</param>
        /// <param name="value">Byte value to patch.</param>
        internal void PatchByteAt(int offset, byte value)
        {
            int endPosition = _writer.Length;
            _writer.Seek(offset);
            _writer.WriteByteSafe(value);
            _writer.Seek(endPosition);
        }

        /// <inheritdoc />
        public void WriteByte(byte value)
        {
            _writer.WriteByteSafe(value);
        }

        /// <inheritdoc />
        public void WriteBool(bool value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteInt16(short value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteUInt16(ushort value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteInt32(int value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteUInt32(uint value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteInt64(long value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteUInt64(ulong value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteSingle(float value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteDouble(double value)
        {
            _writer.WriteValueSafe(value);
        }

        /// <inheritdoc />
        public void WriteString(string value)
        {
            if (value == null)
            {
                _writer.WriteValueSafe(false);
                return;
            }

            _writer.WriteValueSafe(true);
            _writer.WriteValueSafe(value, false);
        }

        /// <inheritdoc />
        public void WriteBytes(ReadOnlySpan<byte> source)
        {
            _writer.WriteValueSafe(source.Length);
            if (source.Length == 0)
            {
                return;
            }

            if (_byteScratch.Length < source.Length)
            {
                _byteScratch = new byte[source.Length];
            }

            source.CopyTo(_byteScratch);
            _writer.WriteBytesSafe(_byteScratch, source.Length, 0);
        }

        /// <summary>
        /// Disposes the underlying persistent <see cref="FastBufferWriter"/>.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            if (_writer.IsInitialized)
            {
                _writer.Dispose();
            }
        }
    }
}