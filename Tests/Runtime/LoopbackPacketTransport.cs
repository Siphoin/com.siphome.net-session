using System;
using System.Collections.Generic;
using System.Text;
using Siphome.NetSession.Core;
using Siphome.NetSession.Core.Messaging;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Tests
{
    /// <summary>
    /// In-memory zero-allocation loopback implementation of <see cref="IPacketTransport"/> for unit tests.
    /// </summary>
    internal sealed class LoopbackPacketTransport : IPacketTransport
    {
        private sealed class ByteBufferWriter : IPacketWriter
        {
            private byte[] _buffer = new byte[1024];
            private int _position;

            public int Length => _position;
            public byte[] RawBuffer => _buffer;

            public void Reset()
            {
                _position = 0;
            }

            public void WriteByte(byte value)
            {
                EnsureCapacity(1);
                _buffer[_position++] = value;
            }

            public void WriteBool(bool value)
            {
                WriteByte(value ? (byte)1 : (byte)0);
            }

            public void WriteInt16(short value)
            {
                WriteUInt16((ushort)value);
            }

            public void WriteUInt16(ushort value)
            {
                EnsureCapacity(2);
                _buffer[_position++] = (byte)value;
                _buffer[_position++] = (byte)(value >> 8);
            }

            public void WriteInt32(int value)
            {
                WriteUInt32((uint)value);
            }

            public void WriteUInt32(uint value)
            {
                EnsureCapacity(4);
                _buffer[_position++] = (byte)value;
                _buffer[_position++] = (byte)(value >> 8);
                _buffer[_position++] = (byte)(value >> 16);
                _buffer[_position++] = (byte)(value >> 24);
            }

            public void WriteInt64(long value)
            {
                WriteUInt64((ulong)value);
            }

            public void WriteUInt64(ulong value)
            {
                EnsureCapacity(8);
                for (int i = 0; i < 8; i++)
                {
                    _buffer[_position++] = (byte)(value >> (i * 8));
                }
            }

            public void WriteSingle(float value)
            {
                WriteInt32(BitConverter.SingleToInt32Bits(value));
            }

            public void WriteDouble(double value)
            {
                WriteInt64(BitConverter.DoubleToInt64Bits(value));
            }

            public void WriteString(string value)
            {
                if (value == null)
                {
                    WriteInt32(-1);
                    return;
                }

                int maxByteCount = Encoding.UTF8.GetMaxByteCount(value.Length);
                EnsureCapacity(4 + maxByteCount);
                int byteCount = Encoding.UTF8.GetBytes(value, 0, value.Length, _buffer, _position + 4);
                WriteInt32(byteCount);
                _position += byteCount;
            }

            public void WriteBytes(ReadOnlySpan<byte> source)
            {
                WriteInt32(source.Length);
                EnsureCapacity(source.Length);
                source.CopyTo(new Span<byte>(_buffer, _position, source.Length));
                _position += source.Length;
            }

            private void EnsureCapacity(int extra)
            {
                int required = _position + extra;
                if (required <= _buffer.Length)
                {
                    return;
                }

                int newSize = _buffer.Length * 2;
                while (newSize < required)
                {
                    newSize *= 2;
                }

                Array.Resize(ref _buffer, newSize);
            }
        }

        private sealed class ByteBufferReader : IPacketReader
        {
            private byte[] _buffer;
            private int _length;
            private int _position;

            public int RemainingBytes => _length - _position;

            public void SetSource(byte[] buffer, int length, int startOffset)
            {
                _buffer = buffer;
                _length = length;
                _position = startOffset;
            }

            public byte ReadByte()
            {
                return _buffer[_position++];
            }

            public bool ReadBool()
            {
                return ReadByte() != 0;
            }

            public short ReadInt16()
            {
                return (short)ReadUInt16();
            }

            public ushort ReadUInt16()
            {
                ushort v = (ushort)(_buffer[_position] | (_buffer[_position + 1] << 8));
                _position += 2;
                return v;
            }

            public int ReadInt32()
            {
                return (int)ReadUInt32();
            }

            public uint ReadUInt32()
            {
                uint v = (uint)(
                    _buffer[_position]
                    | (_buffer[_position + 1] << 8)
                    | (_buffer[_position + 2] << 16)
                    | (_buffer[_position + 3] << 24));
                _position += 4;
                return v;
            }

            public long ReadInt64()
            {
                return (long)ReadUInt64();
            }

            public ulong ReadUInt64()
            {
                ulong v = 0;
                for (int i = 0; i < 8; i++)
                {
                    v |= ((ulong)_buffer[_position + i]) << (i * 8);
                }

                _position += 8;
                return v;
            }

            public float ReadSingle()
            {
                return BitConverter.Int32BitsToSingle(ReadInt32());
            }

            public double ReadDouble()
            {
                return BitConverter.Int64BitsToDouble(ReadInt64());
            }

            public string ReadString()
            {
                int len = ReadInt32();
                if (len < 0)
                {
                    return null;
                }

                string s = Encoding.UTF8.GetString(_buffer, _position, len);
                _position += len;
                return s;
            }

            public int ReadBytes(Span<byte> destination)
            {
                int len = ReadInt32();
                new ReadOnlySpan<byte>(_buffer, _position, len).CopyTo(destination);
                _position += len;
                return len;
            }
        }

        private readonly IRoomService _roomService;
        private readonly ByteBufferWriter _writer = new ByteBufferWriter();
        private readonly ByteBufferReader _reader = new ByteBufferReader();
        private readonly List<PlayerId> _deliveredRecipients = new List<PlayerId>(16);
        private PlayerId[] _roomPlayerBuffer = new PlayerId[64];

        /// <summary>
        /// Initializes a new <see cref="LoopbackPacketTransport"/>.
        /// </summary>
        /// <param name="roomService">Room service used to resolve room broadcast recipients.</param>
        public LoopbackPacketTransport(IRoomService roomService)
        {
            _roomService = roomService;
        }

        /// <summary>
        /// Gets or sets the simulated local client sender identifier used when calling <see cref="EndWriteToServer"/>.
        /// </summary>
        public PlayerId SimulatedLocalSenderId { get; set; } = PlayerId.FromClientId(1);

        /// <summary>
        /// Gets the list of player IDs that received server-to-client packets during the test.
        /// </summary>
        public IReadOnlyList<PlayerId> DeliveredRecipients => _deliveredRecipients;

        /// <inheritdoc />
        public event Action<uint, IPacketReader> OnClientPacketReceived;

        /// <inheritdoc />
        public event Action<PlayerId, uint, IPacketReader> OnServerPacketReceived;

        /// <summary>
        /// Clears the recorded server-to-client delivery log.
        /// </summary>
        public void ClearRecordedRecipients()
        {
            _deliveredRecipients.Clear();
        }

        /// <inheritdoc />
        public IPacketWriter BeginWrite(uint messageId)
        {
            _writer.Reset();
            _writer.WriteUInt32(messageId);
            return _writer;
        }

        /// <inheritdoc />
        public void EndWriteToServer(PacketDelivery delivery)
        {
            _reader.SetSource(_writer.RawBuffer, _writer.Length, 0);
            uint messageId = _reader.ReadUInt32();
            OnServerPacketReceived?.Invoke(SimulatedLocalSenderId, messageId, _reader);
        }

        /// <inheritdoc />
        public void EndWriteToPlayer(PlayerId targetPlayerId, PacketDelivery delivery)
        {
            _deliveredRecipients.Add(targetPlayerId);
            _reader.SetSource(_writer.RawBuffer, _writer.Length, 0);
            uint messageId = _reader.ReadUInt32();
            OnClientPacketReceived?.Invoke(messageId, _reader);
        }

        /// <inheritdoc />
        public void EndWriteToRoom(RoomId roomId, PacketDelivery delivery, PlayerId excludePlayerId = default)
        {
            if (!_roomService.TryGetRoom(roomId, out IRoomInstance room))
            {
                return;
            }

            if (_roomPlayerBuffer.Length < room.PlayerCount)
            {
                _roomPlayerBuffer = new PlayerId[room.PlayerCount];
            }

            int count = room.GetPlayerIds(_roomPlayerBuffer);
            for (int i = 0; i < count; i++)
            {
                PlayerId recipient = _roomPlayerBuffer[i];
                if (excludePlayerId.IsValid && recipient == excludePlayerId)
                {
                    continue;
                }

                _deliveredRecipients.Add(recipient);
                _reader.SetSource(_writer.RawBuffer, _writer.Length, 0);
                uint messageId = _reader.ReadUInt32();
                OnClientPacketReceived?.Invoke(messageId, _reader);
            }
        }
    }
}