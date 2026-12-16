namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Optional lifecycle callbacks invoked when an object is attached to or detached from a room scope.
    /// </summary>
    public interface IRoomLifecycle
    {
        /// <summary>
        /// Called when the object is registered inside <paramref name="room"/>.
        /// </summary>
        /// <param name="room">Owning room instance.</param>
        void OnAttached(IRoomInstance room);

        /// <summary>
        /// Called when the object is removed from its room or when the room is disposed.
        /// </summary>
        void OnDetached();
    }
}