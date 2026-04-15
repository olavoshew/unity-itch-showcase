using System.Collections.Generic;
using UnityEngine;

namespace CounterweightPipeline.Slime
{
    /// <summary>
    /// Object pool for LiquidBlob instances.
    /// Prewarms on Awake, expands if empty.
    /// </summary>
    public class LiquidBlobPool : MonoBehaviour
    {
        public static LiquidBlobPool Instance { get; private set; }

        [SerializeField] private GameObject blobPrefab;
        [SerializeField] private int prewarmCount = 30;
        [SerializeField] private int maxPoolSize = 100;

        private readonly Queue<LiquidBlob> pool = new();
        private readonly HashSet<LiquidBlob> activeBlobs = new();
        private int totalCreated;

        public int ActiveCount => activeBlobs.Count;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            for (int i = 0; i < prewarmCount; i++)
                CreateBlob();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public LiquidBlob GetBlob(Vector3 position)
        {
            // Clean up any destroyed blobs in the queue
            while (pool.Count > 0 && pool.Peek() == null)
                pool.Dequeue();

            LiquidBlob blob;
            if (pool.Count > 0)
            {
                blob = pool.Dequeue();
            }
            else if (totalCreated < maxPoolSize)
            {
                blob = CreateBlob();
            }
            else
            {
                return null; // At capacity
            }

            blob.transform.position = position;
            blob.gameObject.SetActive(true);
            blob.Rb.linearVelocity = Vector3.zero;
            blob.Rb.angularVelocity = Vector3.zero;
            activeBlobs.Add(blob);
            return blob;
        }

        public void ReturnBlob(LiquidBlob blob)
        {
            if (blob == null) return;
            if (!activeBlobs.Remove(blob)) return;

            blob.gameObject.SetActive(false);
            blob.transform.parent = transform;
            pool.Enqueue(blob);
        }

        public void ReturnAllBlobs()
        {
            // Copy to avoid modifying during iteration
            var active = new List<LiquidBlob>(activeBlobs);
            foreach (var blob in active)
            {
                if (blob != null)
                    ReturnBlob(blob);
            }
        }

        private LiquidBlob CreateBlob()
        {
            var obj = Instantiate(blobPrefab, transform);
            obj.SetActive(false);
            var blob = obj.GetComponent<LiquidBlob>();
            pool.Enqueue(blob);
            totalCreated++;
            return blob;
        }
    }
}
