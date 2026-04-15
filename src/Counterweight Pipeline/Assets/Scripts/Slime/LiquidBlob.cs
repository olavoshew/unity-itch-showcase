using UnityEngine;

namespace CounterweightPipeline.Slime
{
    /// <summary>
    /// A single physics-based liquid blob (small Rigidbody sphere).
    /// Pooled by LiquidBlobPool. Returns to pool on unsafe collision.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class LiquidBlob : MonoBehaviour
    {
        [SerializeField] private LayerMask safeCollisionLayers;

        private Rigidbody rb;
        private Renderer blobRenderer;

        public Rigidbody Rb => rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            blobRenderer = GetComponentInChildren<Renderer>();
        }

        private void OnEnable()
        {
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            // If the blob hits something outside safe layers (ground, environment), return to pool
            int otherLayer = 1 << collision.gameObject.layer;
            if ((safeCollisionLayers.value & otherLayer) == 0)
            {
                ReturnToPool();
            }
        }

        public void ReturnToPool()
        {
            var pool = LiquidBlobPool.Instance;
            if (pool != null)
                pool.ReturnBlob(this);
            else
                gameObject.SetActive(false);
        }
    }
}
