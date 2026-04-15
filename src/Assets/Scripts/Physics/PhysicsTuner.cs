using UnityEngine;

namespace CounterweightPipeline.Physics
{
    /// <summary>
    /// Debug helper: runtime sliders for physics tuning.
    /// Toggle with F1 key. Only useful during development.
    /// </summary>
    public class PhysicsTuner : MonoBehaviour
    {
        [Header("Global Physics")]
        [SerializeField] private float timeScale = 1f;
        [SerializeField] private int solverIterations = 12;
        [SerializeField] private int solverVelocityIterations = 4;

        private bool showGUI;

        private void Start()
        {
            UnityEngine.Physics.defaultSolverIterations = solverIterations;
            UnityEngine.Physics.defaultSolverVelocityIterations = solverVelocityIterations;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
                showGUI = !showGUI;

            Time.timeScale = timeScale;
        }

        private void OnGUI()
        {
            if (!showGUI) return;

            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.Box("Physics Tuner (F1 to toggle)");

            GUILayout.Label($"Time Scale: {timeScale:F2}");
            timeScale = GUILayout.HorizontalSlider(timeScale, 0.1f, 2f);

            GUILayout.Label($"Solver Iterations: {solverIterations}");
            solverIterations = (int)GUILayout.HorizontalSlider(solverIterations, 1, 30);
            UnityEngine.Physics.defaultSolverIterations = solverIterations;

            GUILayout.Label($"Solver Velocity Iterations: {solverVelocityIterations}");
            solverVelocityIterations = (int)GUILayout.HorizontalSlider(solverVelocityIterations, 1, 15);
            UnityEngine.Physics.defaultSolverVelocityIterations = solverVelocityIterations;

            GUILayout.EndArea();
        }
    }
}
