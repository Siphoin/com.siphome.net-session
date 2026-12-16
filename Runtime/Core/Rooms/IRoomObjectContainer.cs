namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Isolated per-room registry managing lifecycle, ticking, and disposal of simulation worlds and objects.
    /// </summary>
    public interface IRoomObjectContainer
    {
        /// <summary>
        /// Gets the number of registered type bindings in this room.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Registers an object instance under type <typeparamref name="T"/> within this room.
        /// </summary>
        /// <typeparam name="T">Service or object key type.</typeparam>
        /// <param name="instance">Instance to bind to this room.</param>
        void Register<T>(T instance) where T : class;

        /// <summary>
        /// Attempts to retrieve a registered room object of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Service or object key type.</typeparam>
        /// <param name="instance">Outputs the instance if registered.</param>
        /// <returns>True if found; otherwise false.</returns>
        bool TryGet<T>(out T instance) where T : class;

        /// <summary>
        /// Retrieves a registered room object of type <typeparamref name="T"/> or throws if missing.
        /// </summary>
        /// <typeparam name="T">Service or object key type.</typeparam>
        /// <returns>Registered instance.</returns>
        T GetRequired<T>() where T : class;

        /// <summary>
        /// Checks whether an object is registered under type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Service or object key type.</typeparam>
        /// <returns>True if registered.</returns>
        bool Contains<T>() where T : class;

        /// <summary>
        /// Unregisters the binding for <typeparamref name="T"/> and detaches/disposes the object if no other keys reference it.
        /// </summary>
        /// <typeparam name="T">Service or object key type.</typeparam>
        /// <returns>True if removed; otherwise false.</returns>
        bool Remove<T>() where T : class;

        /// <summary>
        /// Detaches and disposes all registered objects in this room.
        /// </summary>
        void Clear();
    }
}