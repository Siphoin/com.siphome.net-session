using System;
using System.Collections.Generic;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Per-room object scope supporting tick-safe registration/removal and deterministic reverse-order disposal.
    /// </summary>
    public sealed class RoomObjectContainer : IRoomObjectContainer, IDisposable
    {
        private readonly IRoomInstance _ownerRoom;
        private readonly Dictionary<Type, object> _byType;
        private readonly List<object> _orderedInstances;
        private readonly Dictionary<object, int> _referenceCounts;
        private readonly List<IRoomTickable> _tickables;
        private readonly List<IRoomTickable> _pendingTickableAdds;
        private readonly List<IRoomTickable> _pendingTickableRemovals;
        private bool _isTicking;
        private bool _isDisposed;

        /// <summary>
        /// Initializes a new <see cref="RoomObjectContainer"/> owned by <paramref name="ownerRoom"/>.
        /// </summary>
        /// <param name="ownerRoom">Owning room instance.</param>
        public RoomObjectContainer(IRoomInstance ownerRoom)
        {
            _ownerRoom = ownerRoom ?? throw new ArgumentNullException(nameof(ownerRoom));
            _byType = new Dictionary<Type, object>(8);
            _orderedInstances = new List<object>(8);
            _referenceCounts = new Dictionary<object, int>(8);
            _tickables = new List<IRoomTickable>(8);
            _pendingTickableAdds = new List<IRoomTickable>(4);
            _pendingTickableRemovals = new List<IRoomTickable>(4);
        }

        /// <inheritdoc />
        public int Count => _byType.Count;

        /// <inheritdoc />
        public void Register<T>(T instance) where T : class
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(RoomObjectContainer));
            }

            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            Type key = typeof(T);
            if (_byType.ContainsKey(key))
            {
                throw new InvalidOperationException($"An object of type {key.FullName} is already registered in room {_ownerRoom.Id}.");
            }

            _byType.Add(key, instance);

            if (_referenceCounts.TryGetValue(instance, out int refCount))
            {
                _referenceCounts[instance] = refCount + 1;
                return;
            }

            _referenceCounts.Add(instance, 1);
            _orderedInstances.Add(instance);

            if (instance is IRoomTickable tickable)
            {
                if (_isTicking)
                {
                    _pendingTickableRemovals.Remove(tickable);
                    _pendingTickableAdds.Add(tickable);
                }
                else
                {
                    _tickables.Add(tickable);
                }
            }

            if (instance is IRoomLifecycle lifecycle)
            {
                lifecycle.OnAttached(_ownerRoom);
            }
        }

        /// <inheritdoc />
        public bool TryGet<T>(out T instance) where T : class
        {
            if (_byType.TryGetValue(typeof(T), out object raw))
            {
                instance = (T)raw;
                return true;
            }

            instance = null;
            return false;
        }

        /// <inheritdoc />
        public T GetRequired<T>() where T : class
        {
            if (!TryGet(out T instance))
            {
                throw new KeyNotFoundException($"No object of type {typeof(T).FullName} is registered in room {_ownerRoom.Id}.");
            }

            return instance;
        }

        /// <inheritdoc />
        public bool Contains<T>() where T : class
        {
            return _byType.ContainsKey(typeof(T));
        }

        /// <inheritdoc />
        public bool Remove<T>() where T : class
        {
            Type key = typeof(T);
            if (!_byType.TryGetValue(key, out object instance))
            {
                return false;
            }

            _byType.Remove(key);

            int remainingRefs = _referenceCounts[instance] - 1;
            if (remainingRefs > 0)
            {
                _referenceCounts[instance] = remainingRefs;
                return true;
            }

            _referenceCounts.Remove(instance);
            _orderedInstances.Remove(instance);

            if (instance is IRoomTickable tickable)
            {
                if (_isTicking)
                {
                    _pendingTickableAdds.Remove(tickable);
                    _pendingTickableRemovals.Add(tickable);
                }
                else
                {
                    _tickables.Remove(tickable);
                }
            }

            DetachAndDisposeInstance(instance);
            return true;
        }

        /// <summary>
        /// Advances all <see cref="IRoomTickable"/> objects registered in this room.
        /// </summary>
        /// <param name="deltaTime">Elapsed simulation time in seconds.</param>
        public void Tick(float deltaTime)
        {
            if (_isDisposed || _tickables.Count == 0)
            {
                return;
            }

            _isTicking = true;
            try
            {
                for (int i = 0; i < _tickables.Count; i++)
                {
                    _tickables[i].Tick(deltaTime);
                }
            }
            finally
            {
                _isTicking = false;
                FlushPendingTickableMutations();
            }
        }

        /// <inheritdoc />
        public void Clear()
        {
            _byType.Clear();
            _referenceCounts.Clear();
            _tickables.Clear();
            _pendingTickableAdds.Clear();
            _pendingTickableRemovals.Clear();

            for (int i = _orderedInstances.Count - 1; i >= 0; i--)
            {
                DetachAndDisposeInstance(_orderedInstances[i]);
            }

            _orderedInstances.Clear();
        }

        /// <summary>
        /// Clears, detaches, and disposes all objects owned by this room.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            Clear();
        }

        private void FlushPendingTickableMutations()
        {
            for (int i = 0; i < _pendingTickableRemovals.Count; i++)
            {
                _tickables.Remove(_pendingTickableRemovals[i]);
            }

            _pendingTickableRemovals.Clear();

            for (int i = 0; i < _pendingTickableAdds.Count; i++)
            {
                _tickables.Add(_pendingTickableAdds[i]);
            }

            _pendingTickableAdds.Clear();
        }

        private static void DetachAndDisposeInstance(object instance)
        {
            if (instance is IRoomLifecycle lifecycle)
            {
                lifecycle.OnDetached();
            }

            if (instance is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}