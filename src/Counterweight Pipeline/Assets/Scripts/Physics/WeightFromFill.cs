using UnityEngine;
using CounterweightPipeline.Slime;
using CounterweightPipeline.Building;

namespace CounterweightPipeline.Physics
{
    /// <summary>
    /// Updates Rigidbody mass based on blob fill level.
    /// More blobs inside the pipe = more mass = more sag.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(PieceDefinition))]
    public class WeightFromFill : MonoBehaviour
    {
        private Rigidbody rb;
        private PieceDefinition piece;
        private PipeBlobTracker tracker;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            piece = GetComponent<PieceDefinition>();
            tracker = GetComponent<PipeBlobTracker>();
        }

        private void FixedUpdate()
        {
            if (tracker == null || rb == null || piece == null) return;

            float newMass = Mathf.Lerp(piece.EmptyMass, piece.FullMass, tracker.NormalizedFill);
            rb.mass = newMass;
        }
    }
}
