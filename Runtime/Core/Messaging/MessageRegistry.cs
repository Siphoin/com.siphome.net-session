using System;
using System.Collections.Generic;

namespace Siphome.NetSession.Core.Messaging
{
    /// <summary>
    /// Instance-based deterministic registry mapping <see cref="INetworkMessage"/> types to 32-bit wire identifiers.
    /// </summary>
    public sealed class MessageRegistry
    {
        private readonly Dictionary<Type, uint> _typeToId;
        private readonly Dictionary<uint, Type> _idToType;

        /// <summary>
        /// Initializes a new <see cref="MessageRegistry"/>.
        /// </summary>
        /// <param name="initialCapacity">Initial capacity for registered message types.</param>
        public MessageRegistry(int initialCapacity = 32)
        {
            _typeToId = new Dictionary<Type, uint>(initialCapacity);
            _idToType = new Dictionary<uint, Type>(initialCapacity);
        }

        /// <summary>
        /// Gets the number of registered message types.
        /// </summary>
        public int Count => _typeToId.Count;

        /// <summary>
        /// Registers message type <typeparamref name="T"/> using a deterministic FNV-1a hash of its full type name.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <returns>Assigned 32-bit message identifier.</returns>
        public uint Register<T>() where T : INetworkMessage, new()
        {
            Type type = typeof(T);
            if (_typeToId.TryGetValue(type, out uint existingId))
            {
                return existingId;
            }

            uint hashedId = ComputeFnv1a32(type.FullName);
            if (_idToType.TryGetValue(hashedId, out Type collidingType))
            {
                throw new InvalidOperationException(
                    $"Hash collision ({hashedId}) between {type.FullName} and {collidingType.FullName}. Register one with an explicit ID.");
            }

            _typeToId.Add(type, hashedId);
            _idToType.Add(hashedId, type);
            return hashedId;
        }

        /// <summary>
        /// Registers message type <typeparamref name="T"/> with an explicit wire identifier.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="messageId">Explicit non-zero wire identifier.</param>
        public void Register<T>(uint messageId) where T : INetworkMessage, new()
        {
            if (messageId == 0U)
            {
                throw new ArgumentOutOfRangeException(nameof(messageId), "MessageId 0 is reserved.");
            }

            Type type = typeof(T);
            if (_typeToId.TryGetValue(type, out uint existingId))
            {
                if (existingId != messageId)
                {
                    throw new InvalidOperationException(
                        $"Message {type.FullName} is already registered with ID {existingId}, cannot re-register as {messageId}.");
                }

                return;
            }

            if (_idToType.TryGetValue(messageId, out Type existingType))
            {
                throw new InvalidOperationException(
                    $"MessageId {messageId} is already assigned to {existingType.FullName}.");
            }

            _typeToId.Add(type, messageId);
            _idToType.Add(messageId, type);
        }

        /// <summary>
        /// Attempts to resolve the wire identifier for <typeparamref name="T"/> in O(1) time with zero allocations.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <param name="messageId">Outputs the registered identifier.</param>
        /// <returns>True if registered; otherwise false.</returns>
        public bool TryGetMessageId<T>(out uint messageId) where T : INetworkMessage, new()
        {
            return _typeToId.TryGetValue(typeof(T), out messageId);
        }

        /// <summary>
        /// Checks whether <typeparamref name="T"/> is registered.
        /// </summary>
        /// <typeparam name="T">Message type.</typeparam>
        /// <returns>True if registered; otherwise false.</returns>
        public bool IsRegistered<T>() where T : INetworkMessage, new()
        {
            return _typeToId.ContainsKey(typeof(T));
        }

        private static uint ComputeFnv1a32(string text)
        {
            const uint fnvOffsetBasis = 2166136261U;
            const uint fnvPrime = 16777619U;

            uint hash = fnvOffsetBasis;
            if (!string.IsNullOrEmpty(text))
            {
                for (int i = 0; i < text.Length; i++)
                {
                    char c = text[i];
                    hash ^= (byte)(c & 0xFF);
                    hash *= fnvPrime;
                    hash ^= (byte)((c >> 8) & 0xFF);
                    hash *= fnvPrime;
                }
            }

            return hash == 0U ? 1U : hash;
        }
    }
}