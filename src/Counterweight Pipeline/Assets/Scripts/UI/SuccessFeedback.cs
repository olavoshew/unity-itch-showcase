using UnityEngine;
using CounterweightPipeline.Core;

namespace CounterweightPipeline.UI
{
    /// <summary>
    /// Displays success feedback when the goal is reached.
    /// Screen flash + "SUCCESS" text + restart prompt.
    /// </summary>
    public class SuccessFeedback : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float flashDuration = 0.5f;
        [SerializeField] private Color flashColor = new Color(0.2f, 1f, 0.3f, 0.3f);

        private bool showSuccess;
        private float flashAlpha;
        private float flashTimer;

        private GUIStyle titleStyle;
        private GUIStyle subtitleStyle;
        private Texture2D flashTexture;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(GameState state)
        {
            if (state == GameState.Success)
            {
                showSuccess = true;
                flashTimer = flashDuration;
                flashAlpha = 1f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                showSuccess = false;
            }
        }

        private void Update()
        {
            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;
                flashAlpha = Mathf.Clamp01(flashTimer / flashDuration);
            }
        }

        private void OnGUI()
        {
            if (!showSuccess) return;

            InitStyles();

            // Screen flash overlay
            if (flashAlpha > 0.01f)
            {
                if (flashTexture == null)
                {
                    flashTexture = new Texture2D(1, 1);
                    flashTexture.SetPixel(0, 0, Color.white);
                    flashTexture.Apply();
                }

                Color c = flashColor;
                c.a *= flashAlpha;
                GUI.color = c;
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), flashTexture);
                GUI.color = Color.white;
            }

            // Success text
            float cx = Screen.width * 0.5f;
            float cy = Screen.height * 0.5f;

            GUI.Label(new Rect(cx - 200, cy - 60, 400, 80), "PIPELINE COMPLETE", titleStyle);
            GUI.Label(new Rect(cx - 200, cy + 20, 400, 40), "Press R to try again", subtitleStyle);
        }

        private void InitStyles()
        {
            if (titleStyle != null) return;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 42,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.2f, 1f, 0.3f) }
            };

            subtitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 20,
                normal = { textColor = new Color(1f, 1f, 1f, 0.7f) }
            };
        }
    }
}
