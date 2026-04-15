using UnityEngine;
using CounterweightPipeline.Core;
using CounterweightPipeline.Building;

namespace CounterweightPipeline.Slime
{
    /// <summary>
    /// Listens for flow start and activates the BlobEmitter on the source valve.
    /// Blob physics handles the rest (gravity, collisions, catching).
    /// </summary>
    public class SlimeFlowManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PipeNetwork pipeNetwork;
        [SerializeField] private ValveInteractable sourceValve;
        [SerializeField] private GoalTank goalTank;

        private bool flowActive;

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
            flowActive = true;
        }

        private void HandleReset()
        {
            flowActive = false;
        }
    }
}
