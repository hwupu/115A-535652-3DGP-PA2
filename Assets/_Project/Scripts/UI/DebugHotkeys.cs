using PuzzleMaster.Core;
using PuzzleMaster.Puzzles;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PuzzleMaster.UI
{
    /// <summary>
    /// Demo / testing hotkeys (PO request after Sprint 4), active only while Playing:
    ///   F1 → time's up: the countdown runs out now and the normal time-out path follows (Lost).
    ///   F2 → solves puzzles 1–4, so the final gate opens; walk through it to win.
    /// Draws a one-line reminder in the top-left corner, above the HUD timer.
    /// Adds itself to the GameStateManager's object whenever a scene with one loads, so it needs
    /// no setup run or scene change, and also works in the build. On a Mac keyboard, press fn+F1 / fn+F2
    /// unless "Use F1, F2, etc. keys as standard function keys" is on.
    /// </summary>
    public class DebugHotkeys : MonoBehaviour
    {
        [Tooltip("Show the hotkey reminder in the top-left corner during gameplay.")]
        [SerializeField] private bool showHelp = true;

        [Tooltip("Reminder font size at 1080p; scales with the screen height like the HUD.")]
        [SerializeField] private int fontSize = 18;

        [Tooltip("Reminder text.")]
        [SerializeField] private string helpText = "F1: Time's Up    F2: Solve puzzles 1–4 (opens the gate)";

        private GameInput input;
        private GameStateManager gameState;
        private CountdownTimer timer;
        private PuzzleManager puzzles;
        private GUIStyle style;

        // ---------- Self-install ----------

        // BeforeSceneLoad: subscribe early, so sceneLoaded also fires for the first scene.
        // Unsubscribe first, in case "Enter Play Mode" skips the domain reload.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var manager = FindAnyObjectByType<GameStateManager>();
            if (manager == null || FindAnyObjectByType<DebugHotkeys>() != null) return;   // not a game scene, or already there
            manager.gameObject.AddComponent<DebugHotkeys>();
        }

        // ---------- Setup ----------

        // Found by component (not dragged in), because this component is added at runtime.
        private void Awake()
        {
            input = FindAnyObjectByType<GameInput>();
            gameState = FindAnyObjectByType<GameStateManager>();
            timer = FindAnyObjectByType<CountdownTimer>();
            puzzles = FindAnyObjectByType<PuzzleManager>();
            if (input == null) Debug.LogWarning($"{nameof(DebugHotkeys)}: no GameInput in the scene; F1 / F2 won't work.", this);
            if (timer == null) Debug.LogWarning($"{nameof(DebugHotkeys)}: no CountdownTimer in the scene; F1 won't work.", this);
            if (puzzles == null) Debug.LogWarning($"{nameof(DebugHotkeys)}: no PuzzleManager in the scene; F2 won't work.", this);
        }

        private void OnEnable()
        {
            if (input == null) return;
            input.DebugTimeUpPressed += OnTimeUp;
            input.DebugSolveAllPressed += OnSolveAll;
        }

        private void OnDisable()
        {
            if (input == null) return;
            input.DebugTimeUpPressed -= OnTimeUp;
            input.DebugSolveAllPressed -= OnSolveAll;
        }

        private bool Playing => gameState != null && gameState.State == GameState.Playing;

        // ---------- Hotkeys ----------

        private void OnTimeUp()
        {
            if (!Playing || timer == null) return;
            Debug.Log("F1 (debug): time's up");
            timer.ForceExpire();
        }

        private void OnSolveAll()
        {
            if (!Playing || puzzles == null) return;
            Debug.Log("F2 (debug): solving puzzles 1–4");
            puzzles.DebugSolveAllButLast();
        }

        // ---------- Reminder text ----------

        // IMGUI, so the reminder needs no Canvas object. Drawn above "Time Remaining", with the HUD's left margin.
        private void OnGUI()
        {
            if (!showHelp || !Playing) return;

            float scale = Screen.height / 1080f;   // the HUD's CanvasScaler reference height
            style ??= new GUIStyle(GUI.skin.label) { wordWrap = false };
            style.fontSize = Mathf.Max(10, Mathf.RoundToInt(fontSize * scale));

            var rect = new Rect(40f * scale, 4f * scale, Screen.width, style.fontSize * 1.6f);
            var shadow = new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height);
            style.normal.textColor = new Color(0f, 0f, 0f, 0.8f);
            GUI.Label(shadow, helpText, style);
            style.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
            GUI.Label(rect, helpText, style);
        }
    }
}
