using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header ("Game Over")]
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private AudioClip gameOverSound;

    [Header("Pause")]
    [SerializeField] private GameObject pauseScreen;

    private void Awake()
    {
        gameOverScreen.SetActive(false);
        pauseScreen.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            //If pause screen already active unpause and viceversa
            PauseGame(!pauseScreen.activeInHierarchy);
        }
    }

    #region Game Over
    //Activate game over screen
    public void GameOver()
    {
        gameOverScreen.SetActive(true);
        SoundManager.instance.PlaySound(gameOverSound);
    }

    //Restart level
    public void Restart()
    {
        // 1. Unpause the game timescale
        Time.timeScale = 1f;

        // 2. Stop microphone using the active device name
        MicrophoneCharger micCharger = FindFirstObjectByType<MicrophoneCharger>();
        if (micCharger != null)
        {
            string activeDevice = micCharger.MicDevice;
            if (!string.IsNullOrEmpty(activeDevice))
            {
                Microphone.End(activeDevice);
            }
        }

        // 3. Reset static health state
        Health.ResetSavedHealth();

        // 4. Stop BGM so it restarts fresh when Level 1 loads
        if (SoundManager.instance != null)
            SoundManager.instance.StopMusic();

        // 5. Reload Level 1 (start of the game)
        SceneManager.LoadScene("Level 1");
    }

    //Main Menu
    public void MainMenu()
    {
        // 1. Unpause the game timescale
        Time.timeScale = 1f;

        // 2. Stop microphone using the active device name
        MicrophoneCharger micCharger = FindFirstObjectByType<MicrophoneCharger>();
        if (micCharger != null)
        {
            string activeDevice = micCharger.MicDevice;
            if (!string.IsNullOrEmpty(activeDevice))
            {
                Microphone.End(activeDevice);
            }
        }

        // 3. Reset static health state
        Health.ResetSavedHealth();

        // 4. Load Main Menu scene
        SceneManager.LoadScene(0);
    }

    //Quit game/exit play mode if in Editor
    public void Quit()
    {
        Application.Quit(); //Quits the game (only works in build)

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; //Exits play mode (will only be executed in the editor)
#endif
    }
    #endregion

    #region Pause
    public void PauseGame(bool status)
    {
        //If status == true pause | if status == false unpause
        pauseScreen.SetActive(status);

        //When pause status is true change timescale to 0 (time stops)
        //when it's false change it back to 1 (time goes by normally)
        if (status)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }
    public void SoundVolume()
    {
        SoundManager.instance.ChangeSoundVolume(0.2f);
    }
    public void MusicVolume()
    {
        SoundManager.instance.ChangeMusicVolume(0.2f);
    }
    #endregion
}