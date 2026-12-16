using System;

namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Zero-allocation binary packet writer abstraction implemented by transport adapters.
    /// </summary>
    public interface IPacketWriter
    {
        /// <summary>
        /// Gets the number of bytes written so far into the current packet.
        /// </summary>
        int Length { get; }

        /// <summary>
        /// Writes a single unsigned byte.
        /// </summary>
        /// <param name="value">Byte value.</param>
        void WriteByte(byte value);

        /// <summary>
        /// Writes a boolean value.
        /// </summary>
        /// <param name="value">Boolean value.</param>
        void WriteBool(bool value);

        /// <summary>
        /// Writes a 16-bit signed integer.
        /// </summary>
        /// <param name="value">Value to write.</param>
        void WriteInt16(short value);

        /// <summary>
        /// Writes a 16-bit unsigned integer.
        /// </summary>
        /// <param name="value">Value to write.</param>
        void WriteUInt16(ushort value);

        /// <summary>
        /// Writes a 32-bit signed integer.
        /// </summary>
        /// <param name="value">Value to write.</param>
        void WriteInt32(int value);

        /// <summary>
        /// Writes a 32-bit unsigned integer.
        /// </summary>
        /// <param name="value">Value to write.</param>
        void WriteUInt32(uint value);

        /// <summary>
        /// Writes a 64-bit signed integer.
        /// </summary>
        /// <param name="value">Value to write.</param>
        void WriteInt64(long value);

        /// <summary>
        /// Writes a 64-bit unsigned integer.
        /// </summary>
        /// <param name="value">Value to write.</param>
        void WriteUInt64(ulong value);

        /// <summary>
        /// Writes a 32-bit IEEE 754 floating-point value.
        /// </summary>
        /// <param name="value">Value to write.</param>
        void WriteSingle(float value);

        /// <summary>
        /// Writes a 64-bit IEEE 754 floating-point value.
        /// </summary>
        /// <param name="value">Value to write.</param>
        void WriteDouble(double value);

        /// <summary>
        /// Writes a length-prefixed UTF-8 string (or null marker if null).
        /// </summary>
        /// <param name="value">String to write.</param>
        void WriteString(string value);

        /// <summary>
        /// Writes raw bytes from <paramref name="source"/> prefixed by their length.
        /// </summary>
        /// <param name="source">Source byte span.</param>
        void WriteBytes(ReadOnlySpan<byte> source);
    }
}