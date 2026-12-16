using System;
using System.Collections.Generic;

namespace Siphome.NetSession.Core.Data
{
    /// <summary>
    /// Default <see cref="ICustomDataContainer"/> implementation that avoids struct boxing on repeated reads and writes.
    /// </summary>
    public sealed class CustomDataContainer : ICustomDataContainer
    {
        private interface IDataSlot
        {
        }

        private sealed class DataSlot<T> : IDataSlot
        {
            public T Value;
        }

        private readonly Dictionary<Type, IDataSlot> _slots;

        /// <summary>
        /// Initializes a new <see cref="CustomDataContainer"/>.
        /// </summary>
        /// <param name="initialCapacity">Optional initial dictionary capacity.</param>
        public CustomDataContainer(int initialCapacity = 4)
        {
            _slots = new Dictionary<Type, IDataSlot>(initialCapacity);
        }

        /// <inheritdoc />
        public void Set<T>(T value)
        {
            Type key = typeof(T);
            if (_slots.TryGetValue(key, out IDataSlot existing))
            {
                ((DataSlot<T>)existing).Value = value;
                return;
            }

            _slots.Add(key, new DataSlot<T> { Value = value });
        }

        /// <inheritdoc />
        public bool TryGet<T>(out T value)
        {
            if (_slots.TryGetValue(typeof(T), out IDataSlot existing))
            {
                value = ((DataSlot<T>)existing).Value;
                return true;
            }

            value = default;
            return false;
        }

        /// <inheritdoc />
        public T GetOrCreate<T>(Func<T> factory)
        {
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            Type key = typeof(T);
            if (_slots.TryGetValue(key, out IDataSlot existing))
            {
                return ((DataSlot<T>)existing).Value;
            }

            T created = factory();
            _slots.Add(key, new DataSlot<T> { Value = created });
            return created;
        }

        /// <inheritdoc />
        public bool Contains<T>()
        {
            return _slots.ContainsKey(typeof(T));
        }

        /// <inheritdoc />
        public bool Remove<T>()
        {
            return _slots.Remove(typeof(T));
        }

        /// <inheritdoc />
        public void Clear()
        {
            _slots.Clear();
        }
    }
}