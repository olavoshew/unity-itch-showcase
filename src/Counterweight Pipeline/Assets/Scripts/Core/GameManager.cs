using UnityEngine;
using UnityEngine.SceneManagement;

namespace CounterweightPipeline.Core
{
    /// <summary>
    /// Drives the game state machine: Idle -> Building -> FlowActive -> Success.
    /// One instance in the scene. Listens to events, never called directly by gameplay scripts.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameState CurrentState { get; private set; } = GameState.Idle;

        [Header("Settings")]
        [SerializeField] private float successDisplayDuration = 3f;

        private float successTimer;

        private void OnEnable()
        {
            GameEvents.OnGoalReached += HandleGoalReached;
            GameEvents.OnFlowStarted += HandleFlowStarted;
        }

        private void OnDisable()
        {
            GameEvents.OnGoalReached -= HandleGoalReached;
            GameEvents.OnFlowStarted -= HandleFlowStarted;
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            SetState(GameState.Building);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetScene();
                return;
            }

            if (CurrentState == GameState.Success)
            {
                successTimer -= Time.deltaTime;
                if (successTimer <= 0f)
                {
                    // Stay on success screen until R is pressed
                }
            }
        }

        private void SetState(GameState newState)
        {
            if (CurrentState == newState) return;
            CurrentState = newState;
            GameEvents.FireGameStateChanged(newState);
        }

        private void HandleFlowStarted()
        {
            if (CurrentState == GameState.Building)
            {
                SetState(GameState.FlowActive);
            }
        }

        private void HandleGoalReached()
        {
            if (CurrentState == GameState.FlowActive)
            {
                SetState(GameState.Success);
                successTimer = successDisplayDuration;
            }
        }

        private void ResetScene()
        {
            CurrentState = GameState.Idle;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
