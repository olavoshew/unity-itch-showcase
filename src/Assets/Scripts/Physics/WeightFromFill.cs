using UnityEngine;
using CounterweightPipeline.Slime;
using CounterweightPipeline.Building;

namespace CounterweightPipeline.Physics
{
    /// <summary>
    /// Updates Rigidbody mass based on slime fill amount.
    /// This is the bridge between the slime system and the physics system:
    /// more slime = more mass = more sag = different socket alignment.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(PieceDefinition))]
    public class WeightFromFill : MonoBehaviour
    {
        private Rigidbody rb;
        private PieceDefinition piece;
        private SlimeSegment segment;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            piece = GetComponent<PieceDefinition>();
            segment = GetComponent<SlimeSegment>();
        }

        private void FixedUpdate()
        {
            if (segment == null || rb == null || piece == null) return;

            float newMass = Mathf.Lerp(piece.EmptyMass, piece.FullMass, segment.FillAmount);
            rb.mass = newMass;
        }
    }
}
