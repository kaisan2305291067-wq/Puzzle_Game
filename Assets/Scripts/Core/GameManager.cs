using UnityEngine;
using UnityEngine.SceneManagement;
using VaultEscape.UI;

namespace VaultEscape.Core
{
    /// <summary>
    /// Represents the high-level states of a Neon Vault Escape run.
    /// </summary>
    public enum GameState
    {
        Menu,
        Playing,
        GameOver,
        Win
    }

    /// <summary>
    /// Central state machine, countdown timer, audio feedback, and scene flow controller.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private const string TimeoutReason = "Time's up";

        private static bool s_skipStartOnNextLoad;

        [Header("Rules & Flow")]
        [SerializeField] private float timeLimit = 10f;
        [SerializeField] private bool skipStartScreenOnRestart = true;
        [SerializeField] private string levelLabel = "Level 1";

        [Header("References")]
        [SerializeField] private UIManager uiManager;

        [Header("Audio (Optional)")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip deathClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip buttonClickClip;

        private bool _runEnded;

        /// <summary>
        /// Active scene GameManager instance.
        /// </summary>
        public static GameManager Instance { get; private set; }

        /// <summary>
        /// Current state of the game state machine.
        /// </summary>
        public GameState CurrentState { get; private set; } = GameState.Menu;

        /// <summary>
        /// Returns true only while gameplay is active.
        /// </summary>
        public bool IsPlaying => CurrentState == GameState.Playing;

        /// <summary>
        /// Remaining countdown time in seconds.
        /// </summary>
        public float RemainingTime { get; private set; }

        /// <summary>
        /// Configured time limit for this level in seconds.
        /// </summary>
        public float TimeLimit => timeLimit;

        /// <summary>
        /// Display label for the active level.
        /// </summary>
        public string LevelLabel => levelLabel;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            RemainingTime = timeLimit;
        }

        private void Start()
        {
            if (uiManager != null)
            {
                uiManager.SetLevelLabel(levelLabel);
                uiManager.UpdateTimer(RemainingTime);
            }

            if (s_skipStartOnNextLoad)
            {
                s_skipStartOnNextLoad = false;
                StartGame();
            }
            else
            {
                SetState(GameState.Menu, forceNotify: true);
                if (uiManager != null)
                {
                    uiManager.ShowStartPanel();
                }
            }
        }

        private void Update()
        {
            if (CurrentState != GameState.Playing || _runEnded)
            {
                return;
            }

            RemainingTime = Mathf.Max(0f, RemainingTime - Time.deltaTime);
            if (uiManager != null)
            {
                uiManager.UpdateTimer(RemainingTime);
            }

            if (RemainingTime <= 0f)
            {
                GameOver(TimeoutReason);
            }
        }

        /// <summary>
        /// Starts or restarts gameplay from the Start screen, resetting the countdown timer.
        /// </summary>
        public void StartGame()
        {
            PlayButtonClick();
            _runEnded = false;
            RemainingTime = timeLimit;

            if (uiManager != null)
            {
                uiManager.UpdateTimer(RemainingTime);
                uiManager.ShowHUD();
            }

            SetState(GameState.Playing);
        }

        /// <summary>
        /// Ends the current run as a failure with the given reason. Guarded against duplicate calls.
        /// </summary>
        /// <param name="reason">Human-readable failure reason displayed on the Game Over panel.</param>
        public void GameOver(string reason)
        {
            if (CurrentState != GameState.Playing || _runEnded)
            {
                return;
            }

            _runEnded = true;
            SetState(GameState.GameOver);
            PlayClip(deathClip);

            if (uiManager != null)
            {
                uiManager.ShowGameOver(reason);
            }
        }

        /// <summary>
        /// Ends the current run as a victory if gameplay is active and time remains. Guarded against duplicate calls.
        /// </summary>
        public void Win()
        {
            if (CurrentState != GameState.Playing || _runEnded || RemainingTime <= 0f)
            {
                return;
            }

            _runEnded = true;
            float timeTaken = Mathf.Max(0f, timeLimit - RemainingTime);
            SetState(GameState.Win);
            PlayClip(winClip);

            if (uiManager != null)
            {
                uiManager.ShowWin(timeTaken);
            }
        }

        /// <summary>
        /// Reloads the active scene, optionally skipping the Start screen on reload.
        /// </summary>
        public void RestartLevel()
        {
            PlayButtonClick();
            s_skipStartOnNextLoad = skipStartScreenOnRestart;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// Loads the next level in Build Settings, wrapping back to index 0 after the final level.
        /// </summary>
        public void NextLevel()
        {
            PlayButtonClick();
            s_skipStartOnNextLoad = false;

            int sceneCount = SceneManager.sceneCountInBuildSettings;
            if (sceneCount <= 0)
            {
                return;
            }

            int nextIndex = (SceneManager.GetActiveScene().buildIndex + 1) % sceneCount;
            SceneManager.LoadScene(nextIndex);
        }

        /// <summary>
        /// Plays the optional button click audio clip.
        /// </summary>
        public void PlayButtonClick()
        {
            PlayClip(buttonClickClip);
        }

        private void SetState(GameState newState, bool forceNotify = false)
        {
            if (!forceNotify && CurrentState == newState)
            {
                return;
            }

            GameState previousState = CurrentState;
            CurrentState = newState;
            Debug.Log($"[GameManager] State transition: {previousState} -> {newState}");
        }

        private void PlayClip(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }
    }
}
