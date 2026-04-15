using System.Collections.Generic;
using UnityEngine;
using CounterweightPipeline.Core;
using CounterweightPipeline.Building;

namespace CounterweightPipeline.Slime
{
    /// <summary>
    /// Propagates slime through the connected pipe network from the source valve.
    /// Flow is simulated as a BFS fill process: each segment fills over time,
    /// and flow passes to the next segment when the current one is sufficiently full.
    /// 
    /// Critical: alignment is re-evaluated every frame via PipeNetwork.
    /// If sag breaks a connection, flow stops. If sag creates a connection, flow resumes.
    /// </summary>
    public class SlimeFlowManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PipeNetwork pipeNetwork;
        [SerializeField] private ValveInteractable sourceValve;
        [SerializeField] private GoalTank goalTank;

        [Header("Flow Settings")]
        [SerializeField] private float fillRate = 0.4f;
        [SerializeField] private float flowThreshold = 0.7f;
        [SerializeField] private float drainRate = 0.05f;

        private bool flowActive;
        private readonly HashSet<SlimeSegment> reachableSegments = new();

        private void OnEnable()
        {
            GameEvents.OnFlowStarted += HandleFlowStarted;
        }

        private void OnDisable()
        {
            GameEvents.OnFlowStarted -= HandleFlowStarted;
        }

        private void HandleFlowStarted()
        {
            flowActive = true;
        }

        private void FixedUpdate()
        {
            if (!flowActive) return;
            if (sourceValve == null || !sourceValve.IsOpen) return;

            UpdateFlow();
        }

        private void UpdateFlow()
        {
            PieceDefinition sourcePiece = sourceValve.SourcePiece;
            if (sourcePiece == null) return;

            // Get current connected path from source
            List<PieceDefinition> path = pipeNetwork.GetConnectedPath(sourcePiece);

            // Track which segments are currently reachable
            reachableSegments.Clear();

            bool flowBlocked = false;

            for (int i = 0; i < path.Count; i++)
            {
                var piece = path[i];
                if (!piece.CanCarrySlime) continue;

                var segment = piece.GetComponent<SlimeSegment>();
                if (segment == null) continue;

                reachableSegments.Add(segment);

                if (flowBlocked) continue;

                // Fill this segment
                segment.FillAmount += fillRate * Time.fixedDeltaTime;

                // Flow passes to next segment only if this one is full enough
                if (segment.FillAmount < flowThreshold)
                {
                    flowBlocked = true;
                }
            }

            // Check if flow reached the goal tank
            CheckGoalConnection(path);

            // Drain segments that are no longer reachable
            DrainUnreachableSegments();
        }

        private void CheckGoalConnection(List<PieceDefinition> path)
        {
            if (goalTank == null) return;

            // Check if any piece in the path has a socket aligned with the goal tank
            var goalPiece = goalTank.GetComponent<PieceDefinition>();
            if (goalPiece == null) return;

            foreach (var piece in path)
            {
                var segment = piece.GetComponent<SlimeSegment>();
                if (segment == null || segment.FillAmount < flowThreshold) continue;

                // Check if this piece connects to the goal
                foreach (var socket in piece.Sockets)
                {
                    if (socket.ConnectedTo == null) continue;
                    if (socket.ConnectedTo.OwnerPiece == goalPiece)
                    {
                        goalTank.AddSlime(fillRate * Time.fixedDeltaTime);
                        return;
                    }
                }
            }
        }

        private void DrainUnreachableSegments()
        {
            foreach (var piece in pipeNetwork.RegisteredPieces)
            {
                var segment = piece.GetComponent<SlimeSegment>();
                if (segment == null) continue;
                if (reachableSegments.Contains(segment)) continue;
                if (segment.FillAmount <= 0f) continue;

                segment.DrainSlowly(drainRate);
            }
        }
    }
}
