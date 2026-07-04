using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level3WaveManager : MonoBehaviour
{
    public static Level3WaveManager Instance { get; private set; }

    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject golemPrefab;
    [SerializeField] private GameObject rangedPrefab;

    [Header("Collectible & Portal Assets")]
    [SerializeField] private GameObject healthCollectiblePrefab;
    [SerializeField] private RuntimeAnimatorController portalAnimatorController;
    [SerializeField] private AudioClip portalSpawnSound;

    [Header("Spawning Configuration")]
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float dropChance = 0.45f;

    // Hardcoded spawn positions as requested:
    // x=23,y=14; x=23,y=22; x=-12,y=14; and x=2,y=18
    private Vector2[] spawnPositions = new Vector2[]
    {
        new Vector2(23f, 14f),
        new Vector2(23f, 22f),
        new Vector2(-12f, 14f),
        new Vector2(2f, 18f)
    };

    private int currentWave = 1;
    private int wave1Total = 10;
    private int wave2Total = 20;

    private int enemiesSpawnedInWave = 0;
    private int enemiesDefeatedInWave = 0;
    private int totalEnemiesDefeated = 0;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool isSpawning = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Force the player to BossLevel damage mode in Level 3, as requested
        Health playerHealth = FindFirstObjectByType<Health>();
        if (playerHealth != null)
        {
            playerHealth.SetBossLevel(true);
            Debug.Log("[Level3WaveManager] Set player damage mode to BossLevel.");
        }

        // Configure HighJumpDeath fixedDeathY to 32f so players can jump to platforms
        HighJumpDeath hjd = FindFirstObjectByType<HighJumpDeath>();
        if (hjd != null)
        {
            hjd.SetFixedDeathY(32f);
            Debug.Log("[Level3WaveManager] Configured HighJumpDeath fixedDeathY to 32f.");
        }

        // Start the wave system after a 2-second delay
        StartCoroutine(WaveSystemRoutine());
    }

    private IEnumerator WaveSystemRoutine()
    {
        Debug.Log("[Level3WaveManager] Starting Wave 1 in 2 seconds...");
        yield return new WaitForSeconds(2.0f);

        // --- Wave 1 ---
        currentWave = 1;
        enemiesSpawnedInWave = 0;
        enemiesDefeatedInWave = 0;
        isSpawning = true;
        
        while (enemiesSpawnedInWave < wave1Total)
        {
            SpawnEnemy(enemiesSpawnedInWave);
            enemiesSpawnedInWave++;
            yield return new WaitForSeconds(spawnInterval);
        }
        isSpawning = false;

        // Wait until Wave 1 is cleared
        while (enemiesDefeatedInWave < wave1Total)
        {
            yield return null;
        }

        Debug.Log("[Level3WaveManager] Wave 1 Cleared! Starting Wave 2 in 3 seconds...");
        yield return new WaitForSeconds(3.0f);

        // --- Wave 2 ---
        currentWave = 2;
        enemiesSpawnedInWave = 0;
        enemiesDefeatedInWave = 0;
        isSpawning = true;

        while (enemiesSpawnedInWave < wave2Total)
        {
            SpawnEnemy(enemiesSpawnedInWave);
            enemiesSpawnedInWave++;
            yield return new WaitForSeconds(spawnInterval);
        }
        isSpawning = false;

        // Wait until Wave 2 is cleared
        while (enemiesDefeatedInWave < wave2Total)
        {
            yield return null;
        }

        // --- Level Cleared: Spawn Exit Portal ---
        SpawnExitPortal();
    }

    private void SpawnEnemy(int index)
    {
        // Round-robin selection of spawn position
        Vector2 spawnPos = spawnPositions[index % spawnPositions.Length];
        
        // Alternate Golem (Melee) and Ranged Golem
        bool spawnGolem = (index % 2 == 0);
        GameObject spawnedEnemy = null;

        if (spawnGolem)
        {
            if (golemPrefab != null)
            {
                spawnedEnemy = Instantiate(golemPrefab, spawnPos, Quaternion.identity);
                spawnedEnemy.name = $"Wave{currentWave}_Golem_{index}";
                
                // Add chasing AI
                var ai = spawnedEnemy.AddComponent<Level3EnemyAI>();
                
                // Add death tracker
                var tracker = spawnedEnemy.AddComponent<Level3EnemyDeathTracker>();
                tracker.Setup(healthCollectiblePrefab, dropChance);
            }
        }
        else
        {
            if (rangedPrefab != null)
            {
                // Instantiate the RangedEnemyHolder
                var holder = Instantiate(rangedPrefab, spawnPos, Quaternion.identity);
                holder.name = $"Wave{currentWave}_Ranged_{index}";

                // The actual ranged enemy object is the child MoonPebbleGolem
                Transform child = holder.transform.Find("MoonPebbleGolem");
                if (child != null)
                {
                    // Offset parent position so that the child is exactly at spawnPos (taking scale into account)
                    Vector3 localPos = child.localPosition;
                    Vector3 worldOffset = holder.transform.TransformPoint(localPos) - holder.transform.position;
                    holder.transform.position = (Vector3)spawnPos - worldOffset;

                    spawnedEnemy = child.gameObject;
                    
                    // Add chasing AI
                    var ai = spawnedEnemy.AddComponent<Level3EnemyAI>();

                    // Add death tracker
                    var tracker = spawnedEnemy.AddComponent<Level3EnemyDeathTracker>();
                    tracker.Setup(healthCollectiblePrefab, dropChance);
                }
            }
        }

        if (spawnedEnemy != null)
        {
            activeEnemies.Add(spawnedEnemy);
            Debug.Log($"[Level3WaveManager] Spawned {spawnedEnemy.name} at {spawnPos}.");
        }
    }

    public void OnEnemyDefeated(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
        }
        
        enemiesDefeatedInWave++;
        totalEnemiesDefeated++;
        
        Debug.Log($"[Level3WaveManager] Enemy defeated! Defeated in Wave: {enemiesDefeatedInWave}, Total Defeated: {totalEnemiesDefeated}/30.");
    }

    private void SpawnExitPortal()
    {
        Vector2 portalPos = new Vector2(21f, 15f);
        Debug.Log($"[Level3WaveManager] Spawned Exit Portal at {portalPos}.");

        // Play portal sound if assigned
        if (portalSpawnSound != null && SoundManager.instance != null)
        {
            SoundManager.instance.PlaySound(portalSpawnSound);
        }

        // Create Portal GameObject
        GameObject portal = new GameObject("DoorToLvlBoss");
        portal.transform.position = portalPos;
        portal.transform.localScale = new Vector3(8f, 8f, 1f);
        
        // Rotate portal clockwise 90 degrees as requested
        portal.transform.rotation = Quaternion.Euler(0f, 0f, -90f);

        // Add SpriteRenderer
        var sr = portal.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = "Foreground";
        sr.sortingOrder = 5;

        // Add Animator
        var animator = portal.AddComponent<Animator>();
        if (portalAnimatorController != null)
        {
            animator.runtimeAnimatorController = portalAnimatorController;
            animator.Play("Spell-NoEffect");
        }

        // Add BoxCollider2D for triggers
        var col = portal.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.5f, 0.5f); // Portal hitbox

        // Add LevelExit component to transition to Boss scene
        var exit = portal.AddComponent<LevelExit>();
        
        // Expose next scene setting via field/reflection or set directly
        var field = typeof(LevelExit).GetField("nextSceneName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(exit, "Boss");
        }
    }
}
