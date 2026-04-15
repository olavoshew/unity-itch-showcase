using System.Collections.Generic;
using UnityEngine;

namespace CounterweightPipeline.Slime
{
    /// <summary>
    /// Tracks blobs inside a pipe piece via trigger volumes.
    /// Provides NormalizedFill for the weight system.
    /// Optionally guides blobs toward the exit socket (useful for elbows).
    /// </summary>
    public class PipeBlobTracker : MonoBehaviour
    {
        [Header("Capacity")]
        [SerializeField] private int maxBlobCapacity = 10;

        [Header("Guidance (optional)")]
        [SerializeField] private Transform exitSocket;
        [SerializeField] private float guideForce = 0.5f;

        private readonly HashSet<LiquidBlob> blobsInside = new();

        public int BlobCount => blobsInside.Count;
        public float NormalizedFill => maxBlobCapacity > 0
            ? Mathf.Clamp01((float)blobsInside.Count / maxBlobCapacity)
            : 0f;

        private void OnTriggerEnter(Collider other)
        {
            var blob = other.GetComponent<LiquidBlob>();
            if (blob != null)
                blobsInside.Add(blob);
        }

        private void OnTriggerExit(Collider other)
        {
            var blob = other.GetComponent<LiquidBlob>();
            if (blob != null)
                blobsInside.Remove(blob);
        }

        private void FixedUpdate()
        {
            // Clean destroyed/returned blobs
            blobsInside.RemoveWhere(b => b == null || !b.gameObject.activeInHierarchy);

            // Guide blobs toward exit socket (helps with elbows)
            if (exitSocket == null || guideForce <= 0f) return;

            foreach (var blob in blobsInside)
            {
                if (blob == null) continue;
                Vector3 toExit = (exitSocket.position - blob.transform.position).normalized;
                blob.Rb.AddForce(toExit * guideForce, ForceMode.Acceleration);
            }
        }
    }
}
