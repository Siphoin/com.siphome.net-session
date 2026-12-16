namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Implemented by room-scoped objects or simulation worlds that update during their owning room's tick.
    /// </summary>
    public interface IRoomTickable
    {
        /// <summary>
        /// Advances this object's simulation state by <paramref name="deltaTime"/> seconds.
        /// </summary>
        /// <param name="deltaTime">Elapsed simulation step in seconds.</param>
        void Tick(float deltaTime);
    }
}