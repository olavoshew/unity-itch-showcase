using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.Player
{
    /// <summary>
    /// Reads player input and fires events. No gameplay logic here,
    /// just input translation to events.
    /// </summary>
    public class BuildInput : MonoBehaviour
    {
        private void Update()
        {
            if (GameManager.CurrentState == GameState.Success) return;

            HandlePieceSelection();
            HandleBuildActions();
            HandleRotation();
            HandleInteract();
        }

        private void HandlePieceSelection()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                GameEvents.FirePieceSelected(PieceType.StraightPipe);
            else if (Input.GetKeyDown(KeyCode.Alpha2))
                GameEvents.FirePieceSelected(PieceType.ElbowPipe);
            else if (Input.GetKeyDown(KeyCode.Alpha3))
                GameEvents.FirePieceSelected(PieceType.SupportStrut);
        }

        private void HandleBuildActions()
        {
            if (Input.GetMouseButtonDown(0))
                GameEvents.FirePlaceRequested();
            if (Input.GetMouseButtonDown(1))
                GameEvents.FireCancelRequested();
        }

        private void HandleRotation()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0.01f)
                GameEvents.FireRotateRequested(90f);
            else if (scroll < -0.01f)
                GameEvents.FireRotateRequested(-90f);

            if (Input.GetKeyDown(KeyCode.Q))
                GameEvents.FireRotateRequested(-90f);
            if (Input.GetKeyDown(KeyCode.E) && !IsLookingAtInteractable())
                GameEvents.FireRotateRequested(90f);
        }

        private void HandleInteract()
        {
            if (Input.GetKeyDown(KeyCode.E) && IsLookingAtInteractable())
                GameEvents.FireInteractRequested();
        }

        private bool IsLookingAtInteractable()
        {
            Camera cam = Camera.main;
            if (cam == null) return false;

            Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f));
            if (UnityEngine.Physics.Raycast(ray, out RaycastHit hit, 5f))
            {
                return hit.collider.GetComponent<Building.ValveInteractable>() != null;
            }
            return false;
        }
    }
}
