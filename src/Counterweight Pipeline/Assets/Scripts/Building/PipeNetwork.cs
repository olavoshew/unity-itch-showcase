using System.Collections.Generic;
using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.Building
{
    /// <summary>
    /// Tracks all placed pipe pieces and maintains the connection graph.
    /// Re-evaluates socket alignment each physics frame to support
    /// the core mechanic: weight changes structure, structure changes connections.
    /// </summary>
    public class PipeNetwork : MonoBehaviour
    {
        [Header("Connection Tolerances")]
        [SerializeField] private float connectDistance = 0.4f;
        [SerializeField] private float connectAngle = 20f;
        [SerializeField] private float disconnectDistanceMultiplier = 1.4f;
        [SerializeField] private float disconnectAngleMultiplier = 1.4f;

        [Header("Pre-placed Pieces")]
        [SerializeField] private PieceDefinition[] initialPieces;

        public float ConnectDistance => connectDistance;

        private readonly List<PieceDefinition> registeredPieces = new();
        private readonly List<ConnectionSocket> allSockets = new();
        private bool dirty;

        public IReadOnlyList<PieceDefinition> RegisteredPieces => registeredPieces;

        private void Start()
        {
            if (initialPieces != null)
            {
                foreach (var piece in initialPieces)
                {
                    if (piece != null)
                        RegisterPiece(piece);
                }
            }
        }

        public void RegisterPiece(PieceDefinition piece)
        {
            if (registeredPieces.Contains(piece)) return;
            registeredPieces.Add(piece);
            piece.IsPlaced = true;

            foreach (var socket in piece.Sockets)
                allSockets.Add(socket);

            dirty = true;
        }

        public void UnregisterPiece(PieceDefinition piece)
        {
            if (!registeredPieces.Remove(piece)) return;
            piece.IsPlaced = false;

            foreach (var socket in piece.Sockets)
            {
                if (socket.ConnectedTo != null)
                {
                    socket.ConnectedTo.ConnectedTo = null;
                    socket.ConnectedTo = null;
                }
                allSockets.Remove(socket);
            }
            dirty = true;
        }

        private void FixedUpdate()
        {
            // Re-evaluate connections every physics frame.
            // This is the heartbeat of the core mechanic: structural changes affect alignment.
            RebuildConnections();
        }

        /// <summary>
        /// Iterate all socket pairs. Apply hysteresis: connect at tight tolerance,
        /// disconnect at looser tolerance. This prevents oscillation at the boundary.
        /// </summary>
        public void RebuildConnections()
        {
            bool changed = false;

            // Check existing connections for disconnect (loose tolerance)
            for (int i = 0; i < allSockets.Count; i++)
            {
                var socket = allSockets[i];
                if (socket.ConnectedTo == null) continue;

                float disconnectDist = connectDistance * disconnectDistanceMultiplier;
                float disconnectAng = connectAngle * disconnectAngleMultiplier;

                if (!socket.IsAligned(socket.ConnectedTo, disconnectDist, disconnectAng))
                {
                    socket.ConnectedTo.ConnectedTo = null;
                    socket.ConnectedTo = null;
                    changed = true;
                }
            }

            // Check unconnected sockets for new connections (tight tolerance)
            for (int i = 0; i < allSockets.Count; i++)
            {
                if (allSockets[i].IsConnected) continue;

                for (int j = i + 1; j < allSockets.Count; j++)
                {
                    if (allSockets[j].IsConnected) continue;

                    if (allSockets[i].IsAligned(allSockets[j], connectDistance, connectAngle))
                    {
                        allSockets[i].ConnectedTo = allSockets[j];
                        allSockets[j].ConnectedTo = allSockets[i];
                        changed = true;
                        break;
                    }
                }
            }

            if (changed || dirty)
            {
                dirty = false;
                GameEvents.FireConnectionsChanged();
            }
        }

        /// <summary>
        /// BFS traversal from a starting piece through connected sockets.
        /// Returns pieces in flow order. Used by SlimeFlowManager.
        /// </summary>
        public List<PieceDefinition> GetConnectedPath(PieceDefinition startPiece)
        {
            var result = new List<PieceDefinition>();
            var visited = new HashSet<PieceDefinition>();
            var queue = new Queue<PieceDefinition>();

            queue.Enqueue(startPiece);
            visited.Add(startPiece);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                result.Add(current);

                foreach (var socket in current.Sockets)
                {
                    if (socket.ConnectedTo == null) continue;
                    var neighbor = socket.ConnectedTo.OwnerPiece;
                    if (neighbor == null || visited.Contains(neighbor)) continue;
                    if (!neighbor.CanCarrySlime) continue;

                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }

            return result;
        }
    }
}
