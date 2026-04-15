using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.Building
{
    /// <summary>
    /// Attached to the source valve in the scene. Player interacts with E
    /// to start slime flow. Raycast distance check is handled by BuildInput.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ValveInteractable : MonoBehaviour
    {
        [Header("Visual")]
        [SerializeField] private Transform handleTransform;
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float turnSpeed = 180f;

        [Header("References")]
        [SerializeField] private PieceDefinition sourcePiece;

        private bool isOpen;
        private float currentAngle;
        private float targetAngle;

        public bool IsOpen => isOpen;
        public PieceDefinition SourcePiece => sourcePiece;

        private void OnEnable()
        {
            GameEvents.OnInteractRequested += HandleInteract;
        }

        private void OnDisable()
        {
            GameEvents.OnInteractRequested -= HandleInteract;
        }

        private void Start()
        {
            if (sourcePiece == null)
                sourcePiece = GetComponent<PieceDefinition>();
        }

        private void Update()
        {
            if (handleTransform == null) return;

            currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, turnSpeed * Time.deltaTime);
            handleTransform.localRotation = Quaternion.Euler(0f, 0f, currentAngle);
        }

        private void HandleInteract()
        {
            // Check if player is looking at this valve
            Camera cam = Camera.main;
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f));
            if (!UnityEngine.Physics.Raycast(ray, out RaycastHit hit, 5f)) return;
            if (hit.collider.gameObject != gameObject) return;

            ToggleValve();
        }

        private void ToggleValve()
        {
            isOpen = !isOpen;
            targetAngle = isOpen ? openAngle : 0f;

            if (isOpen)
                GameEvents.FireFlowStarted();
        }
    }
}
