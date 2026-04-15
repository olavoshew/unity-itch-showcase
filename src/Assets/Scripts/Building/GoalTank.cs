using UnityEngine;
using CounterweightPipeline.Core;
using CounterweightPipeline.Slime;

namespace CounterweightPipeline.Building
{
    /// <summary>
    /// The goal tank. When slime fills it past the threshold, triggers success.
    /// Visual fill is a scaled internal mesh.
    /// </summary>
    public class GoalTank : MonoBehaviour
    {
        [Header("Fill Visual")]
        [SerializeField] private Transform fillMesh;
        [SerializeField] private float maxFillScaleY = 1f;
        [SerializeField] private Renderer fillRenderer;

        [Header("Goal")]
        [SerializeField] private float fillThreshold = 0.95f;

        private float fillAmount;
        private bool goalReached;

        public float FillAmount => fillAmount;

        /// <summary>
        /// Called by SlimeFlowManager when flow reaches this tank.
        /// </summary>
        public void AddSlime(float amount)
        {
            if (goalReached) return;

            fillAmount = Mathf.Clamp01(fillAmount + amount);
            UpdateVisual();

            if (fillAmount >= fillThreshold)
            {
                goalReached = true;
                GameEvents.FireGoalReached();
            }
        }

        private void UpdateVisual()
        {
            if (fillMesh != null)
            {
                Vector3 scale = fillMesh.localScale;
                scale.y = Mathf.Lerp(0.01f, maxFillScaleY, fillAmount);
                fillMesh.localScale = scale;

                // Move fill mesh up so it grows from the bottom
                Vector3 pos = fillMesh.localPosition;
                pos.y = scale.y * 0.5f;
                fillMesh.localPosition = pos;
            }

            if (fillRenderer != null)
            {
                // Intensify emission as tank fills
                Color slimeColor = new Color(0.2f, 1f, 0.3f) * (1f + fillAmount * 2f);
                fillRenderer.material.SetColor("_EmissionColor", slimeColor);
            }
        }
    }
}
