using UnityEngine;

/// <summary>
/// Persistent singleton that tracks game-wide stats:
/// death count, collectibles picked up, and total play time.
/// Survives scene transitions via DontDestroyOnLoad.
/// </summary>
public class GameStatsManager : MonoBehaviour
{
    public static GameStatsManager Instance { get; private set; }

    [Header("Stats (Read-Only in Inspector)")]
    public int deathCount;
    public int collectiblesCount;
    public float playTimeSeconds;

    // Flag to pause the timer (e.g., during Victory screen with timeScale = 0,
    // we use unscaledDeltaTime so the check is against a separate running flag)
    private bool _isTrackingTime = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Update()
    {
        // Count up play time regardless of timeScale (paused menus, etc.)
        // Stop counting when the victory screen is shown (_isTrackingTime = false)
        if (_isTrackingTime)
        {
            playTimeSeconds += Time.unscaledDeltaTime;
        }
    }

    // ── Public API ────────────────────────────────────────────────

    /// <summary>Reset all stats to zero. Call at the start of a new run.</summary>
    public void ResetStats()
    {
        deathCount        = 0;
        collectiblesCount = 0;
        playTimeSeconds   = 0f;
        _isTrackingTime   = true;
    }

    /// <summary>Increment the death counter by one.</summary>
    public void RegisterDeath()
    {
        deathCount++;
    }

    /// <summary>Increment the collectibles counter by one.</summary>
    public void RegisterCollectible()
    {
        collectiblesCount++;
    }

    /// <summary>
    /// Stop the play-time timer (e.g., when the Victory screen is displayed).
    /// </summary>
    public void StopTimer()
    {
        _isTrackingTime = false;
    }

    /// <summary>
    /// Returns a formatted play-time string.
    /// Format: "MM:SS" normally, "HH:MM:SS" when >= 1 hour.
    /// </summary>
    public string GetFormattedPlayTime()
    {
        int totalSeconds = Mathf.FloorToInt(playTimeSeconds);
        int hours   = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        if (hours > 0)
            return string.Format("{0:D2}:{1:D2}:{2:D2}", hours, minutes, seconds);
        else
            return string.Format("{0:D2}:{1:D2}", minutes, seconds);
    }

    // ── Internal helper ───────────────────────────────────────────

    /// <summary>
    /// Ensures the singleton exists at runtime even if no scene has
    /// pre-placed the GameStatsManager prefab/GameObject.
    /// Call from MenuManager before loading Level 1.
    /// </summary>
    public static void EnsureExists()
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("GameStatsManager");
            go.AddComponent<GameStatsManager>();
            // Awake() will set Instance and call DontDestroyOnLoad
        }
    }
}
