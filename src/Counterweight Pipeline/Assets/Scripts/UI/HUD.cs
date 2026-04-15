using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.UI
{
    /// <summary>
    /// Minimal HUD: shows selected piece, interaction prompts, and crosshair.
    /// Uses OnGUI for zero-dependency UI (no Canvas setup needed).
    /// </summary>
    public class HUD : MonoBehaviour
    {
        private PieceType selectedPiece = PieceType.StraightPipe;
        private bool showInteractPrompt;
        private readonly string[] pieceNames = { "Straight Pipe", "Elbow Pipe", "Support Strut" };

        private GUIStyle centerStyle;
        private GUIStyle bottomStyle;
        private GUIStyle promptStyle;

        private void OnEnable()
        {
            GameEvents.OnPieceSelected += HandlePieceSelected;
        }

        private void OnDisable()
        {
            GameEvents.OnPieceSelected -= HandlePieceSelected;
        }

        private void HandlePieceSelected(PieceType type)
        {
            selectedPiece = type;
        }

        private void Update()
        {
            // Check if looking at valve
            showInteractPrompt = false;
            Camera cam = Camera.main;
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width * 0.5f, Screen.height * 0.5f));
            if (UnityEngine.Physics.Raycast(ray, out RaycastHit hit, 5f))
            {
                if (hit.collider.GetComponent<Building.ValveInteractable>() != null)
                    showInteractPrompt = true;
            }
        }

        private void OnGUI()
        {
            if (GameManager.CurrentState == GameState.Success) return;

            InitStyles();

            // Crosshair
            float cx = Screen.width * 0.5f;
            float cy = Screen.height * 0.5f;
            GUI.Label(new Rect(cx - 5, cy - 5, 10, 10), "+", centerStyle);

            // Selected piece (bottom center)
            string pieceText = $"[{(int)selectedPiece + 1}] {pieceNames[(int)selectedPiece]}";
            GUI.Label(new Rect(0, Screen.height - 60, Screen.width, 30), pieceText, bottomStyle);

            // Controls hint
            string controls = "1/2/3: Select Piece  |  LMB: Place  |  RMB: Undo  |  Q/E/Scroll: Rotate  |  R: Reset";
            GUI.Label(new Rect(0, Screen.height - 30, Screen.width, 30), controls, bottomStyle);

            // Interact prompt
            if (showInteractPrompt)
            {
                GUI.Label(new Rect(cx - 80, cy + 30, 160, 30), "[E] Open Valve", promptStyle);
            }
        }

        private void InitStyles()
        {
            if (centerStyle != null) return;

            centerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };

            bottomStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 14,
                normal = { textColor = new Color(1f, 1f, 1f, 0.8f) }
            };

            promptStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.9f, 0.3f) }
            };
        }
    }
}
