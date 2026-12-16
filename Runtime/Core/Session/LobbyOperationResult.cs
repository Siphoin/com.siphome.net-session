namespace Siphome.NetSession.Core.Session
{
    /// <summary>
    /// Result returned by asynchronous <see cref="ILobbyProvider"/> operations.
    /// </summary>
    public readonly struct LobbyOperationResult
    {
        private LobbyOperationResult(bool success, RoomId roomId, string errorMessage)
        {
            Success = success;
            RoomId = roomId;
            ErrorMessage = errorMessage;
        }

        /// <summary>
        /// Gets a value indicating whether the operation succeeded.
        /// </summary>
        public bool Success { get; }

        /// <summary>
        /// Gets the associated room identifier on success, or <see cref="RoomId.Invalid"/>.
        /// </summary>
        public RoomId RoomId { get; }

        /// <summary>
        /// Gets a diagnostic error message on failure, or null on success.
        /// </summary>
        public string ErrorMessage { get; }

        /// <summary>
        /// Creates a successful <see cref="LobbyOperationResult"/>.
        /// </summary>
        /// <param name="roomId">Associated room identifier.</param>
        /// <returns>Successful result.</returns>
        public static LobbyOperationResult Succeeded(RoomId roomId = default)
        {
            return new LobbyOperationResult(true, roomId, null);
        }

        /// <summary>
        /// Creates a failed <see cref="LobbyOperationResult"/>.
        /// </summary>
        /// <param name="errorMessage">Human-readable failure reason.</param>
        /// <returns>Failed result.</returns>
        public static LobbyOperationResult Failed(string errorMessage)
        {
            return new LobbyOperationResult(false, RoomId.Invalid, errorMessage ?? "Unknown lobby error.");
        }
    }
}