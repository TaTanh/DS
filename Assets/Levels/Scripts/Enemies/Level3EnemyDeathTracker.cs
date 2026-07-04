using UnityEngine;

public class Level3EnemyDeathTracker : MonoBehaviour
{
    private Health health;
    private bool hasCounted = false;
    private GameObject collectiblePrefab;
    private float dropChance = 0.6f;

    public void Setup(GameObject prefab, float chance)
    {
        collectiblePrefab = prefab;
        dropChance = chance;
    }

    private void Start()
    {
        health = GetComponent<Health>();
        if (health == null)
        {
            health = GetComponentInChildren<Health>();
        }
    }

    private void Update()
    {
        if (health != null && !hasCounted)
        {
            // Read private 'dead' field from Health to ensure we count only actual deaths.
            bool isDead = (bool)typeof(Health).GetField("dead", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(health);

            if (isDead)
            {
                hasCounted = true;

                // Disable chasing AI immediately so they stop moving during death animation
                var ai = GetComponent<Level3EnemyAI>();
                if (ai != null)
                {
                    ai.enabled = false;
                }

                // Stop physical movement
                var rb = GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                    rb.bodyType = RigidbodyType2D.Kinematic; // Make kinematic to stop all physics/forces
                }

                // Disable colliders immediately so they don't block player bullets during death animation
                var colliders = GetComponents<Collider2D>();
                foreach (var col in colliders)
                {
                    col.enabled = false;
                }
                var childColliders = GetComponentsInChildren<Collider2D>();
                foreach (var col in childColliders)
                {
                    col.enabled = false;
                }

                // 1. Spawn health collectible (with dropChance)
                if (collectiblePrefab != null && Random.value <= dropChance)
                {
                    Instantiate(collectiblePrefab, transform.position + new Vector3(0f, 0.2f, 0f), Quaternion.identity);
                    Debug.Log("[Level3EnemyDeathTracker] Defeated enemy dropped a heart.");
                }

                // 2. Notify the wave manager (always pass gameObject as activeEnemies tracks the enemy child/body)
                if (Level3WaveManager.Instance != null)
                {
                    Level3WaveManager.Instance.OnEnemyDefeated(gameObject);
                }
                else
                {
                    Debug.LogWarning("[Level3EnemyDeathTracker] Level3WaveManager.Instance is null!");
                }
            }
        }
    }
}
