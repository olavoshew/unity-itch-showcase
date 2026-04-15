using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.Building
{
    /// <summary>
    /// Attached to every placeable piece prefab. Defines type, mass range,
    /// capacity, and references to its connection sockets.
    /// </summary>
    public class PieceDefinition : MonoBehaviour
    {
        [Header("Piece Info")]
        [SerializeField] private PieceType pieceType;
        [SerializeField] private bool canCarrySlime = true;

        [Header("Mass")]
        [SerializeField] private float emptyMass = 1f;
        [SerializeField] private float fullMass = 5f;

        [Header("Slime")]
        [SerializeField] private float capacity = 1f;

        [Header("Sockets")]
        [SerializeField] private ConnectionSocket[] sockets;

        public PieceType Type => pieceType;
        public bool CanCarrySlime => canCarrySlime;
        public float EmptyMass => emptyMass;
        public float FullMass => fullMass;
        public float Capacity => capacity;
        public ConnectionSocket[] Sockets => sockets;

        /// <summary>
        /// True when this piece has been placed in the world (not a ghost preview).
        /// </summary>
        public bool IsPlaced { get; set; }

        private void OnValidate()
        {
            if (sockets == null || sockets.Length == 0)
                sockets = GetComponentsInChildren<ConnectionSocket>();
        }
    }
}
