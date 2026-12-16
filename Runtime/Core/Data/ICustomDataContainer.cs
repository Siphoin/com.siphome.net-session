using System;

namespace Siphome.NetSession.Core.Data
{
    /// <summary>
    /// Type-keyed container allowing rooms and players to attach arbitrary game-specific state.
    /// </summary>
    public interface ICustomDataContainer
    {
        /// <summary>
        /// Stores or overwrites custom data associated with type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Data type key.</typeparam>
        /// <param name="value">Value to store.</param>
        void Set<T>(T value);

        /// <summary>
        /// Attempts to retrieve custom data associated with type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Data type key.</typeparam>
        /// <param name="value">Outputs the stored value if found; otherwise default.</param>
        /// <returns>True if data of type <typeparamref name="T"/> is present.</returns>
        bool TryGet<T>(out T value);

        /// <summary>
        /// Retrieves custom data of type <typeparamref name="T"/>, creating and storing it via <paramref name="factory"/> if absent.
        /// </summary>
        /// <typeparam name="T">Data type key.</typeparam>
        /// <param name="factory">Factory invoked only when the key is missing.</param>
        /// <returns>Existing or newly created value.</returns>
        T GetOrCreate<T>(Func<T> factory);

        /// <summary>
        /// Checks whether custom data of type <typeparamref name="T"/> is stored.
        /// </summary>
        /// <typeparam name="T">Data type key.</typeparam>
        /// <returns>True if present; otherwise false.</returns>
        bool Contains<T>();

        /// <summary>
        /// Removes custom data associated with type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">Data type key.</typeparam>
        /// <returns>True if an entry existed and was removed.</returns>
        bool Remove<T>();

        /// <summary>
        /// Removes all stored custom data entries.
        /// </summary>
        void Clear();
    }
}