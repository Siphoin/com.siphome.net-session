using System;
using System.Collections.Generic;

namespace Siphome.NetSession.Core.Rooms
{
    /// <summary>
    /// Pure C# state machine governing room lifecycle transitions and the Loading-to-InGame client readiness barrier.
    /// </summary>
    public sealed class RoomStateMachine
    {
        private readonly HashSet<PlayerId> _pendingBarrierPlayers;

        /// <summary>
        /// Initializes a new <see cref="RoomStateMachine"/> starting in <see cref="RoomState.Idle"/>.
        /// </summary>
        public RoomStateMachine()
        {
            _pendingBarrierPlayers = new HashSet<PlayerId>();
            CurrentState = RoomState.Idle;
        }

        /// <summary>
        /// Gets the active state of the room.
        /// </summary>
        public RoomState CurrentState { get; private set; }

        /// <summary>
        /// Gets the number of players still awaited at the loading barrier.
        /// </summary>
        public int PendingBarrierCount => _pendingBarrierPlayers.Count;

        /// <summary>
        /// Raised after any state transition as (previousState, newState).
        /// </summary>
        public event Action<RoomState, RoomState> OnStateChanged;

        /// <summary>
        /// Raised when all awaited players complete loading and the barrier opens.
        /// </summary>
        public event Action OnLoadingBarrierCompleted;

        /// <summary>
        /// Transitions from <see cref="RoomState.Idle"/> to <see cref="RoomState.Lobby"/>.
        /// </summary>
        /// <returns>True if the transition succeeded.</returns>
        public bool TryOpenLobby()
        {
            if (CurrentState != RoomState.Idle)
            {
                return false;
            }

            TransitionTo(RoomState.Lobby);
            return true;
        }

        /// <summary>
        /// Transitions from <see cref="RoomState.Lobby"/> to <see cref="RoomState.Loading"/>
        /// and initializes the readiness barrier with all <paramref name="requiredPlayers"/>.
        /// </summary>
        /// <param name="requiredPlayers">Players expected to report loaded before entering <see cref="RoomState.InGame"/>.</param>
        /// <returns>True if the transition succeeded (requires at least one player).</returns>
        public bool TryBeginLoading(ReadOnlySpan<PlayerId> requiredPlayers)
        {
            if (CurrentState != RoomState.Lobby || requiredPlayers.Length == 0)
            {
                return false;
            }

            _pendingBarrierPlayers.Clear();
            for (int i = 0; i < requiredPlayers.Length; i++)
            {
                if (requiredPlayers[i].IsValid)
                {
                    _pendingBarrierPlayers.Add(requiredPlayers[i]);
                }
            }

            if (_pendingBarrierPlayers.Count == 0)
            {
                return false;
            }

            TransitionTo(RoomState.Loading);
            return true;
        }

        /// <summary>
        /// Marks <paramref name="playerId"/> as loaded during <see cref="RoomState.Loading"/>.
        /// Automatically transitions to <see cref="RoomState.InGame"/> once the last awaited player reports loaded.
        /// </summary>
        /// <param name="playerId">Player completing load.</param>
        /// <param name="remainingPlayerCount">Total active players currently in the room.</param>
        /// <returns>True if this call satisfied a pending barrier entry.</returns>
        public bool MarkPlayerLoaded(PlayerId playerId, int remainingPlayerCount)
        {
            if (CurrentState != RoomState.Loading)
            {
                return false;
            }

            bool removed = _pendingBarrierPlayers.Remove(playerId);
            if (!removed)
            {
                return false;
            }

            EvaluateBarrierCompletion(remainingPlayerCount);
            return true;
        }

        /// <summary>
        /// Updates the loading barrier when a player leaves or disconnects during <see cref="RoomState.Loading"/>.
        /// </summary>
        /// <param name="playerId">Player removed from the room.</param>
        /// <param name="remainingPlayerCount">Total active players remaining in the room.</param>
        public void NotifyPlayerRemoved(PlayerId playerId, int remainingPlayerCount)
        {
            if (CurrentState != RoomState.Loading)
            {
                return;
            }

            _pendingBarrierPlayers.Remove(playerId);
            EvaluateBarrierCompletion(remainingPlayerCount);
        }

        /// <summary>
        /// Forces completion of the loading barrier and enters <see cref="RoomState.InGame"/>.
        /// </summary>
        /// <returns>True if the room was in <see cref="RoomState.Loading"/> and transitioned.</returns>
        public bool TryForceCompleteLoading()
        {
            if (CurrentState != RoomState.Loading)
            {
                return false;
            }

            _pendingBarrierPlayers.Clear();
            OnLoadingBarrierCompleted?.Invoke();
            TransitionTo(RoomState.InGame);
            return true;
        }

        /// <summary>
        /// Transitions from <see cref="RoomState.InGame"/> to <see cref="RoomState.PostGame"/>.
        /// </summary>
        /// <returns>True if the transition succeeded.</returns>
        public bool TryEndGame()
        {
            if (CurrentState != RoomState.InGame)
            {
                return false;
            }

            TransitionTo(RoomState.PostGame);
            return true;
        }

        /// <summary>
        /// Transitions from <see cref="RoomState.PostGame"/> back to <see cref="RoomState.Lobby"/>.
        /// </summary>
        /// <returns>True if the transition succeeded.</returns>
        public bool TryReturnToLobby()
        {
            if (CurrentState != RoomState.PostGame)
            {
                return false;
            }

            TransitionTo(RoomState.Lobby);
            return true;
        }

        /// <summary>
        /// Resets the state machine unconditionally back to <see cref="RoomState.Idle"/>.
        /// </summary>
        public void Reset()
        {
            _pendingBarrierPlayers.Clear();
            if (CurrentState != RoomState.Idle)
            {
                TransitionTo(RoomState.Idle);
            }
        }

        private void EvaluateBarrierCompletion(int remainingPlayerCount)
        {
            if (_pendingBarrierPlayers.Count == 0 && remainingPlayerCount > 0)
            {
                OnLoadingBarrierCompleted?.Invoke();
                TransitionTo(RoomState.InGame);
            }
        }

        private void TransitionTo(RoomState nextState)
        {
            RoomState previous = CurrentState;
            CurrentState = nextState;
            OnStateChanged?.Invoke(previous, nextState);
        }
    }
}