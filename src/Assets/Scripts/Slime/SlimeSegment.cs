using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.Slime
{
    /// <summary>
    /// Per-piece slime fill state and visual feedback.
    /// Drives material emission based on fill level.
    /// </summary>
    public class SlimeSegment : MonoBehaviour
    {
        [Header("Visuals")]
        [SerializeField] private Renderer pipeRenderer;
        [SerializeField] private Color emptyColor = new Color(0.5f, 0.55f, 0.6f);
        [SerializeField] private Color slimeColor = new Color(0.2f, 1f, 0.3f);
        [SerializeField] private float maxEmissionIntensity = 3f;
        [SerializeField] private float smoothness = 0.7f;

        private float fillAmount;
        private MaterialPropertyBlock propBlock;

        public float FillAmount
        {
            get => fillAmount;
            set
            {
                fillAmount = Mathf.Clamp01(value);
                UpdateVisual();
                GameEvents.FireSegmentFillChanged(new SlimeSegmentData
                {
                    Piece = gameObject,
                    FillAmount = fillAmount
                });
            }
        }

        private void Awake()
        {
            propBlock = new MaterialPropertyBlock();
            if (pipeRenderer == null)
                pipeRenderer = GetComponentInChildren<Renderer>();
        }

        private void Start()
        {
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (pipeRenderer == null) return;

            pipeRenderer.GetPropertyBlock(propBlock);

            Color baseColor = Color.Lerp(emptyColor, slimeColor, fillAmount);
            propBlock.SetColor("_BaseColor", baseColor);

            Color emission = slimeColor * (fillAmount * maxEmissionIntensity);
            propBlock.SetColor("_EmissionColor", emission);

            propBlock.SetFloat("_Smoothness", Mathf.Lerp(0.2f, smoothness, fillAmount));

            pipeRenderer.SetPropertyBlock(propBlock);
        }

        /// <summary>
        /// Slowly drain slime when disconnected from the network.
        /// Prevents hard oscillation in the fill-weight-alignment loop.
        /// </summary>
        public void DrainSlowly(float drainRate)
        {
            FillAmount = Mathf.Max(0f, fillAmount - drainRate * Time.fixedDeltaTime);
        }
    }
}
