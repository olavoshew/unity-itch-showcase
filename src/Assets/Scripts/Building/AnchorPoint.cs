using UnityEngine;

namespace CounterweightPipeline.Building
{
    /// <summary>
    /// Scene-placed anchor point. Pieces placed on top of anchors get
    /// a kinematic joint to the world, making them fixed attachment points.
    /// </summary>
    public class AnchorPoint : MonoBehaviour
    {
        [SerializeField] private float snapRadius = 1f;

        public float SnapRadius => snapRadius;

        /// <summary>
        /// Check if a world position is within this anchor's snap zone.
        /// </summary>
        public bool IsInRange(Vector3 worldPos)
        {
            return Vector3.Distance(transform.position, worldPos) <= snapRadius;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.6f, 0.1f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, snapRadius);
        }
    }
}
