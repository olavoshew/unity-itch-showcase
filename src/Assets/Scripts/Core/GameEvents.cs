using System;
using UnityEngine;

namespace CounterweightPipeline.Core
{
    public enum GameState
    {
        Idle,
        Building,
        FlowActive,
        Success
    }

    public enum PieceType
    {
        StraightPipe,
        ElbowPipe,
        SupportStrut
    }

    /// <summary>
    /// Static C# events for decoupled system communication.
    /// No singletons needed; any script can subscribe.
    /// </summary>
    public static class GameEvents
    {
        // Game state
        public static event Action<GameState> OnGameStateChanged;
        public static event Action OnResetRequested;

        // Building
        public static event Action<PieceType> OnPieceSelected;
        public static event Action OnPlaceRequested;
        public static event Action OnCancelRequested;
        public static event Action<float> OnRotateRequested; // +90 or -90
        public static event Action OnInteractRequested;

        // Pipe network
        public static event Action OnConnectionsChanged;

        // Slime
        public static event Action OnFlowStarted;
        public static event Action<SlimeSegmentData> OnSegmentFillChanged;

        // Goal
        public static event Action OnGoalReached;

        // --- Fire helpers ---

        public static void FireGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);
        public static void FireResetRequested() => OnResetRequested?.Invoke();
        public static void FirePieceSelected(PieceType type) => OnPieceSelected?.Invoke(type);
        public static void FirePlaceRequested() => OnPlaceRequested?.Invoke();
        public static void FireCancelRequested() => OnCancelRequested?.Invoke();
        public static void FireRotateRequested(float degrees) => OnRotateRequested?.Invoke(degrees);
        public static void FireInteractRequested() => OnInteractRequested?.Invoke();
        public static void FireConnectionsChanged() => OnConnectionsChanged?.Invoke();
        public static void FireFlowStarted() => OnFlowStarted?.Invoke();
        public static void FireSegmentFillChanged(SlimeSegmentData data) => OnSegmentFillChanged?.Invoke(data);
        public static void FireGoalReached() => OnGoalReached?.Invoke();
    }

    public struct SlimeSegmentData
    {
        public GameObject Piece;
        public float FillAmount;
    }
}
