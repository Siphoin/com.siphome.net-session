using System;

namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Zero-allocation binary packet reader abstraction implemented by transport adapters.
    /// </summary>
    public interface IPacketReader
    {
        /// <summary>
        /// Gets the number of unread bytes remaining in the current packet.
        /// </summary>
        int RemainingBytes { get; }

        /// <summary>
        /// Reads a single unsigned byte.
        /// </summary>
        /// <returns>Read byte.</returns>
        byte ReadByte();

        /// <summary>
        /// Reads a boolean value.
        /// </summary>
        /// <returns>Read boolean.</returns>
        bool ReadBool();

        /// <summary>
        /// Reads a 16-bit signed integer.
        /// </summary>
        /// <returns>Read value.</returns>
        short ReadInt16();

        /// <summary>
        /// Reads a 16-bit unsigned integer.
        /// </summary>
        /// <returns>Read value.</returns>
        ushort ReadUInt16();

        /// <summary>
        /// Reads a 32-bit signed integer.
        /// </summary>
        /// <returns>Read value.</returns>
        int ReadInt32();

        /// <summary>
        /// Reads a 32-bit unsigned integer.
        /// </summary>
        /// <returns>Read value.</returns>
        uint ReadUInt32();

        /// <summary>
        /// Reads a 64-bit signed integer.
        /// </summary>
        /// <returns>Read value.</returns>
        long ReadInt64();

        /// <summary>
        /// Reads a 64-bit unsigned integer.
        /// </summary>
        /// <returns>Read value.</returns>
        ulong ReadUInt64();

        /// <summary>
        /// Reads a 32-bit IEEE 754 floating-point value.
        /// </summary>
        /// <returns>Read value.</returns>
        float ReadSingle();

        /// <summary>
        /// Reads a 64-bit IEEE 754 floating-point value.
        /// </summary>
        /// <returns>Read value.</returns>
        double ReadDouble();

        /// <summary>
        /// Reads a length-prefixed UTF-8 string.
        /// </summary>
        /// <returns>Decoded string.</returns>
        string ReadString();

        /// <summary>
        /// Reads a length-prefixed byte sequence into <paramref name="destination"/>.
        /// </summary>
        /// <param name="destination">Caller-owned destination span.</param>
        /// <returns>Number of bytes written into <paramref name="destination"/>.</returns>
        int ReadBytes(Span<byte> destination);
    }
}