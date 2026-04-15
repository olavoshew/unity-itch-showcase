using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.Building
{
    /// <summary>
    /// Handles piece placement: raycast targeting, ghost preview,
    /// socket snapping, rotation, and instantiation.
    /// </summary>
    public class BuildSystem : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PipeNetwork pipeNetwork;
        [SerializeField] private Transform piecesParent;

        [Header("Piece Prefabs (index matches PieceType enum)")]
        [SerializeField] private GameObject[] piecePrefabs;

        [Header("Placement")]
        [SerializeField] private float maxPlaceDistance = 15f;
        [SerializeField] private float snapRadius = 0.5f;
        [SerializeField] private LayerMask placementLayers;
        [SerializeField] private Material ghostValidMaterial;
        [SerializeField] private Material ghostInvalidMaterial;

        private GameObject ghostInstance;
        private int selectedPieceIndex = 0;
        private float currentRotationY;
        private bool hasValidPlacement;

        private void OnEnable()
        {
            GameEvents.OnPieceSelected += HandlePieceSelected;
            GameEvents.OnPlaceRequested += HandlePlace;
            GameEvents.OnCancelRequested += HandleCancel;
            GameEvents.OnRotateRequested += HandleRotate;
        }

        private void OnDisable()
        {
            GameEvents.OnPieceSelected -= HandlePieceSelected;
            GameEvents.OnPlaceRequested -= HandlePlace;
            GameEvents.OnCancelRequested -= HandleCancel;
            GameEvents.OnRotateRequested -= HandleRotate;
        }

        private void Update()
        {
            if (GameManager.CurrentState != GameState.Building &&
                GameManager.CurrentState != GameState.FlowActive)
            {
                HideGhost();
                return;
            }

            UpdateGhostPreview();
        }

        private void HandlePieceSelected(PieceType type)
        {
            selectedPieceIndex = (int)type;
            currentRotationY = 0f;
            DestroyGhost();
        }

        private void HandleRotate(float degrees)
        {
            currentRotationY += degrees;
        }

        private void HandlePlace()
        {
            if (!hasValidPlacement || ghostInstance == null) return;

            Vector3 pos = ghostInstance.transform.position;
            Quaternion rot = ghostInstance.transform.rotation;

            var piece = Instantiate(piecePrefabs[selectedPieceIndex], pos, rot, piecesParent);
            piece.name = piecePrefabs[selectedPieceIndex].name;

            // Enable physics on the placed piece
            var rb = piece.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;

            // Register with pipe network
            var pieceDef = piece.GetComponent<PieceDefinition>();
            if (pieceDef != null)
                pipeNetwork.RegisterPiece(pieceDef);

            // Force connection rebuild so sockets are linked before joint creation
            pipeNetwork.RebuildConnections();

            // Auto-create joints to nearby connected pieces
            var jointManager = piece.GetComponent<Physics.StructuralJointManager>();
            if (jointManager != null)
            {
                jointManager.CreateJointsToNeighbors(pipeNetwork);

                // If piece is near a static surface (anchor/ground), create a world anchor joint
                if (IsOnStaticSurface(pos))
                    jointManager.CreateAnchorJoint(pos + Vector3.down * 0.2f);
            }
        }

        private void HandleCancel()
        {
            // Delete the most recently placed piece (simple undo)
            if (piecesParent.childCount > 0)
            {
                var lastChild = piecesParent.GetChild(piecesParent.childCount - 1);
                var pieceDef = lastChild.GetComponent<PieceDefinition>();
                if (pieceDef != null)
                    pipeNetwork.UnregisterPiece(pieceDef);
                Destroy(lastChild.gameObject);
            }
        }

        private void UpdateGhostPreview()
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f));

            if (!UnityEngine.Physics.Raycast(ray, out RaycastHit hit, maxPlaceDistance, placementLayers))
            {
                HideGhost();
                return;
            }

            EnsureGhostExists();

            Vector3 targetPos = hit.point;
            Quaternion targetRot = Quaternion.Euler(0f, currentRotationY, 0f);

            // Try to snap to a nearby unconnected socket
            targetPos = TrySnapToSocket(targetPos, ref targetRot);

            ghostInstance.transform.position = targetPos;
            ghostInstance.transform.rotation = targetRot;
            ghostInstance.SetActive(true);

            hasValidPlacement = true;
            SetGhostMaterial(ghostValidMaterial);
        }

        private Vector3 TrySnapToSocket(Vector3 worldPos, ref Quaternion rotation)
        {
            float bestDist = snapRadius;
            ConnectionSocket bestTarget = null;
            ConnectionSocket bestGhostSocket = null;

            var ghostSockets = ghostInstance.GetComponentsInChildren<ConnectionSocket>();

            foreach (var piece in pipeNetwork.RegisteredPieces)
            {
                foreach (var socket in piece.Sockets)
                {
                    if (socket.IsConnected) continue;

                    foreach (var gs in ghostSockets)
                    {
                        float dist = Vector3.Distance(socket.transform.position,
                            worldPos + rotation * gs.transform.localPosition);

                        if (dist < bestDist)
                        {
                            bestDist = dist;
                            bestTarget = socket;
                            bestGhostSocket = gs;
                        }
                    }
                }
            }

            if (bestTarget != null && bestGhostSocket != null)
            {
                // Align ghost so that ghostSocket faces opposite to target socket
                // and positions match
                rotation = Quaternion.LookRotation(-bestTarget.transform.forward, Vector3.up);

                // Offset so sockets meet
                Vector3 ghostSocketLocalPos = ghostInstance.transform.InverseTransformPoint(
                    ghostInstance.transform.position + rotation * bestGhostSocket.transform.localPosition);
                Vector3 offset = rotation * bestGhostSocket.transform.localPosition;
                return bestTarget.transform.position - offset;
            }

            return worldPos;
        }

        private void EnsureGhostExists()
        {
            if (ghostInstance != null) return;

            ghostInstance = Instantiate(piecePrefabs[selectedPieceIndex]);
            ghostInstance.name = "GhostPreview";

            // Disable physics and colliders on ghost
            var rb = ghostInstance.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            foreach (var col in ghostInstance.GetComponentsInChildren<Collider>())
                col.enabled = false;

            // Disable gameplay components on ghost
            foreach (var comp in ghostInstance.GetComponentsInChildren<Slime.PipeBlobTracker>())
                comp.enabled = false;
            foreach (var comp in ghostInstance.GetComponentsInChildren<Slime.BlobEmitter>())
                comp.enabled = false;
            foreach (var comp in ghostInstance.GetComponentsInChildren<Physics.WeightFromFill>())
                comp.enabled = false;

            SetGhostMaterial(ghostValidMaterial);
        }

        private void SetGhostMaterial(Material mat)
        {
            if (ghostInstance == null || mat == null) return;
            foreach (var renderer in ghostInstance.GetComponentsInChildren<Renderer>())
                renderer.material = mat;
        }

        private void HideGhost()
        {
            if (ghostInstance != null)
                ghostInstance.SetActive(false);
            hasValidPlacement = false;
        }

        private void DestroyGhost()
        {
            if (ghostInstance != null)
            {
                Destroy(ghostInstance);
                ghostInstance = null;
            }
        }

        private bool IsOnStaticSurface(Vector3 position)
        {
            // Check if there's a static collider below the placement point
            if (UnityEngine.Physics.Raycast(position, Vector3.down, out RaycastHit hit, 1f, placementLayers))
            {
                return hit.collider.gameObject.isStatic;
            }
            return false;
        }
    }
}
