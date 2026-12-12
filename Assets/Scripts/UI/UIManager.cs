using TMPro;
using UnityEngine;

namespace VaultEscape.UI
{
    /// <summary>
    /// Manages visibility and text updates for all four UI panels (Start, HUD, GameOver, Win).
    /// Ensures only one panel is active at a time.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject startPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject winPanel;

        [Header("HUD Text")]
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("Outcome Text")]
        [SerializeField] private TextMeshProUGUI gameOverReasonText;
        [SerializeField] private TextMeshProUGUI winTimeText;

        /// <summary>
        /// Displays the Start screen panel and hides all other panels.
        /// </summary>
        public void ShowStartPanel()
        {
            SetActivePanel(startPanel);
        }

        /// <summary>
        /// Displays the in-game HUD panel and hides all other panels.
        /// </summary>
        public void ShowHUD()
        {
            SetActivePanel(hudPanel);
        }

        /// <summary>
        /// Displays the Game Over panel with the failure reason.
        /// </summary>
        /// <param name="reason">Reason the run ended.</param>
        public void ShowGameOver(string reason)
        {
            if (gameOverReasonText != null)
            {
                gameOverReasonText.text = string.IsNullOrEmpty(reason) ? "Run failed" : reason;
            }

            SetActivePanel(gameOverPanel);
        }

        /// <summary>
        /// Displays the Win panel with the elapsed completion time.
        /// </summary>
        /// <param name="timeTaken">Seconds taken to reach the Extraction Pad.</param>
        public void ShowWin(float timeTaken)
        {
            if (winTimeText != null)
            {
                winTimeText.text = $"You won in {timeTaken:F1} s!";
            }

            SetActivePanel(winPanel);
        }

        /// <summary>
        /// Updates the countdown timer display in the HUD.
        /// </summary>
        /// <param name="remainingSeconds">Remaining time in seconds.</param>
        public void UpdateTimer(float remainingSeconds)
        {
            if (timerText != null)
            {
                timerText.text = $"Time: {Mathf.Max(0f, remainingSeconds):F1}";
            }
        }

        /// <summary>
        /// Updates the level label text in the HUD.
        /// </summary>
        /// <param name="label">Display label for the current level.</param>
        public void SetLevelLabel(string label)
        {
            if (levelText != null)
            {
                levelText.text = label;
            }
        }

        private void SetActivePanel(GameObject targetPanel)
        {
            if (startPanel != null) startPanel.SetActive(startPanel == targetPanel);
            if (hudPanel != null) hudPanel.SetActive(hudPanel == targetPanel);
            if (gameOverPanel != null) gameOverPanel.SetActive(gameOverPanel == targetPanel);
            if (winPanel != null) winPanel.SetActive(winPanel == targetPanel);
        }
    }
}
