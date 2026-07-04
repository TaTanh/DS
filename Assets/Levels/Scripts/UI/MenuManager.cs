using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject creditsPanel;

    [Header("Scene")]
    [SerializeField] private string levelOneSceneName = "Level 1";

    [Header("Save UI")]
    [SerializeField] private GameObject continueButton;
    [SerializeField] private Text startButtonText;

    private void Start()
    {
        bool hasSave = PlayerPrefs.GetInt("SaveExists", 0) == 1;

        if (continueButton != null)
        {
            continueButton.SetActive(hasSave);
        }

        if (startButtonText != null && hasSave)
        {
            startButtonText.text = "New Game";
        }
    }

    public void StartGameLevelOne()
    {
        // Fallback: gọi NewGame để xóa save cũ
        NewGame();
    }

    public void ContinueGame()
    {
        if (PlayerPrefs.GetInt("SaveExists", 0) == 1)
        {
            int savedSceneIndex = PlayerPrefs.GetInt("SavedSceneIndex", 1);
            PlayerPrefs.SetInt("ShouldLoadSave", 1);
            PlayerPrefs.Save();

            // Reset health state tĩnh để load lại từ PlayerPrefs
            Health.ResetSavedHealth();

            SceneManager.LoadScene(savedSceneIndex);
            Debug.Log("[SaveSystem] Loading scene buildIndex: " + savedSceneIndex);
        }
    }

    public void NewGame()
    {
        // Xoá hoàn toàn dữ liệu save cũ
        PlayerPrefs.DeleteKey("SaveExists");
        PlayerPrefs.DeleteKey("SavedSceneIndex");
        PlayerPrefs.DeleteKey("SavedCheckpointX");
        PlayerPrefs.DeleteKey("SavedCheckpointY");
        PlayerPrefs.DeleteKey("SavedCheckpointZ");
        PlayerPrefs.DeleteKey("SavedMaxHealth");
        PlayerPrefs.DeleteKey("ShouldLoadSave");
        PlayerPrefs.Save();

        // Reset health state tĩnh về mặc định
        Health.ResetSavedHealth();

        // Đảm bảo GameStatsManager tồn tại và reset stats cho ván chơi mới
        GameStatsManager.EnsureExists();
        if (GameStatsManager.Instance != null)
            GameStatsManager.Instance.ResetStats();

        // Bắt đầu Level 1
        SceneManager.LoadScene(levelOneSceneName);
        Debug.Log("[SaveSystem] Started New Game!");
    }

    public void OpenCredits()
    {
        if (creditsPanel != null)
            creditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (creditsPanel != null)
            creditsPanel.SetActive(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}