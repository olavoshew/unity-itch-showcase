using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.Slime
{
    /// <summary>
    /// Emits liquid blobs from the source valve at a fixed interval.
    /// Activated when flow starts, deactivated when valve closes.
    /// </summary>
    public class BlobEmitter : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float spawnInterval = 0.15f;
        [SerializeField] private float spawnForce = 3f;
        [SerializeField] private float coneAngle = 10f;

        private bool isEmitting;
        private float timer;

        private void OnEnable()
        {
            GameEvents.OnFlowStarted += HandleFlowStarted;
            GameEvents.OnResetRequested += HandleReset;
        }

        private void OnDisable()
        {
            GameEvents.OnFlowStarted -= HandleFlowStarted;
            GameEvents.OnResetRequested -= HandleReset;
        }

        private void HandleFlowStarted()
        {
            isEmitting = true;
            timer = 0f;
        }

        private void HandleReset()
        {
            isEmitting = false;
            timer = 0f;
            var pool = LiquidBlobPool.Instance;
            if (pool != null)
                pool.ReturnAllBlobs();
        }

        private void FixedUpdate()
        {
            if (!isEmitting) return;

            timer += Time.fixedDeltaTime;
            if (timer < spawnInterval) return;
            timer -= spawnInterval;

            var pool = LiquidBlobPool.Instance;
            if (pool == null) return;

            Transform origin = spawnPoint != null ? spawnPoint : transform;
            var blob = pool.GetBlob(origin.position);
            if (blob == null) return;

            Vector3 dir = RandomDirectionInCone(origin.forward, coneAngle);
            blob.Rb.AddForce(dir * spawnForce, ForceMode.Impulse);
        }

        private static Vector3 RandomDirectionInCone(Vector3 forward, float halfAngle)
        {
            float angleRad = halfAngle * Mathf.Deg2Rad;
            float z = Random.Range(Mathf.Cos(angleRad), 1f);
            float phi = Random.Range(0f, 2f * Mathf.PI);
            float sinTheta = Mathf.Sqrt(1f - z * z);

            Vector3 localDir = new Vector3(sinTheta * Mathf.Cos(phi), sinTheta * Mathf.Sin(phi), z);
            Quaternion rot = Quaternion.LookRotation(forward);
            return rot * localDir;
        }
    }
}
