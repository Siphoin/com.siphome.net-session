using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Siphome.NetSession.Core.Rooms;

namespace Siphome.NetSession.Core.Session
{
    /// <summary>
    /// Abstraction over matchmaking, room discovery, and transport establishment
    /// (implemented by Direct IP initially, replaceable by Steam or Unity Relay/Lobby).
    /// </summary>
    public interface ILobbyProvider
    {
        /// <summary>
        /// Hosts or creates a new lobby/room and prepares the underlying session transport.
        /// </summary>
        /// <param name="config">Desired room configuration.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>Asynchronous operation result containing the created <see cref="RoomId"/>.</returns>
        Task<LobbyOperationResult> CreateLobbyAsync(RoomConfig config, CancellationToken cancellationToken = default);

        /// <summary>
        /// Joins an existing lobby/room described by <paramref name="summary"/>.
        /// </summary>
        /// <param name="summary">Target lobby descriptor.</param>
        /// <param name="playerName">Local player display name.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>Asynchronous operation result.</returns>
        Task<LobbyOperationResult> JoinLobbyAsync(RoomSummary summary, string playerName, CancellationToken cancellationToken = default);

        /// <summary>
        /// Leaves the current lobby and shuts down the active session connection.
        /// </summary>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>Task completing when leave finishes.</returns>
        Task LeaveLobbyAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Queries available lobbies/rooms from the underlying backend.
        /// </summary>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>Read-only list of discovered room summaries.</returns>
        Task<IReadOnlyList<RoomSummary>> QueryLobbiesAsync(CancellationToken cancellationToken = default);
    }
}