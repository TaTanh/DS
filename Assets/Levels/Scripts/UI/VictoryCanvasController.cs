using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Controls the Victory Canvas displayed when the player clears the Boss level
/// and walks into the DoorToLvlMainMenu portal.
///
/// Setup in Inspector:
///   - canvasRoot         → the root GameObject of VictoryCanvas (this script's GameObject)
///   - deathText          → TMP_Text that shows "Deaths: X"
///   - collectiblesText   → TMP_Text that shows "Health Collectibles: X"
///   - playtimeText       → TMP_Text that shows "Play Time: MM:SS"
///
/// Attach this script to the VictoryCanvas GameObject.
/// Wire the "Return to Main Menu" Button's OnClick → OnReturnToMainMenuClicked().
/// </summary>
public class VictoryCanvasController : MonoBehaviour
{
    [Header("Canvas Root")]
    [SerializeField] private GameObject canvasRoot;

    [Header("Stat Text Fields")]
    [SerializeField] private TMP_Text deathText;
    [SerializeField] private TMP_Text collectiblesText;
    [SerializeField] private TMP_Text playtimeText;

    private void Start()
    {
        // Auto-wire references at runtime to prevent serialization issues
        if (canvasRoot == null)
        {
            canvasRoot = gameObject;
        }

        if (deathText == null)
        {
            deathText = transform.Find("StatsContainer/DeathText")?.GetComponent<TMPro.TMP_Text>();
        }

        if (collectiblesText == null)
        {
            collectiblesText = transform.Find("StatsContainer/CollectiblesText")?.GetComponent<TMPro.TMP_Text>();
        }

        if (playtimeText == null)
        {
            playtimeText = transform.Find("StatsContainer/PlaytimeText")?.GetComponent<TMPro.TMP_Text>();
        }

        // Stop the play-time counter before reading it
        if (GameStatsManager.Instance != null)
            GameStatsManager.Instance.StopTimer();

        // Populate stat labels
        if (GameStatsManager.Instance != null)
        {
            if (deathText != null)
                deathText.text = "Deaths: " + GameStatsManager.Instance.deathCount;

            if (collectiblesText != null)
                collectiblesText.text = "Health Collectibles: " + GameStatsManager.Instance.collectiblesCount;

            if (playtimeText != null)
                playtimeText.text = "Play Time: " + GameStatsManager.Instance.GetFormattedPlayTime();
        }
        else
        {
            // Fallback if GameStatsManager was somehow not present
            if (deathText != null)        deathText.text        = "Deaths: --";
            if (collectiblesText != null) collectiblesText.text  = "Health Collectibles: --";
            if (playtimeText != null)     playtimeText.text      = "Play Time: --:--";
        }

        // Ensure the canvas root is active in this dedicated scene
        if (canvasRoot != null)
            canvasRoot.SetActive(true);
    }

    /// <summary>
    /// Called by the "Return to Main Menu" Button's OnClick event.
    /// </summary>
    public void OnReturnToMainMenuClicked()
    {
        // Must resume time before loading a new scene
        Time.timeScale = 1f;

        // Reset health so it doesn't carry over
        Health.ResetSavedHealth();

        SceneManager.LoadScene("MainMenu");
    }
}
