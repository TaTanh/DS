using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    public enum DamageMode
    {
        NormalLevel,
        BossLevel
    }

    [Header("Level Damage Mode")]
    [SerializeField] private DamageMode damageMode = DamageMode.NormalLevel;

    [Header("Health")]
    [SerializeField] private float initialHealth;
    [SerializeField] private float startingMaxHealth;
    [SerializeField] private bool keepHealthBetweenScenes = true;

    public float maxHealth { get; private set; }
    public float currentHealth { get; private set; }

    private static bool hasSavedHealth;
    private static float savedCurrentHealth;
    private static float savedMaxHealth;

    private static System.Collections.Generic.HashSet<string> collectedItems = new System.Collections.Generic.HashSet<string>();

    public static void MarkCollectibleCollected(string id)
    {
        collectedItems.Add(id);
    }

    public static bool IsCollectibleCollected(string id)
    {
        return collectedItems.Contains(id);
    }

    public static void ResetCollectedItems()
    {
        collectedItems.Clear();
    }

    private Animator anim;
    private bool dead;

    [Header("iFrames")]
    [SerializeField] private float iFramesDuration;
    [SerializeField] private int numberOfFlashes;
    private SpriteRenderer spriteRend;

    [Header("Dash iFrames")]
    [Tooltip("Thời gian bất tử khi bắt đầu dash (giây). 0 = tắt tính năng này.")]
    [SerializeField] private float dashIFramesDuration = 0.3f;

    [Header("Components")]
    [SerializeField] private Behaviour[] components;
    private bool invulnerable;

    [Header("Death Sound")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip hurtSound;

    private Coroutine dashIFrameCoroutine;

    public bool CanRespawn => currentHealth > 0;

    private void Awake()
    {
        maxHealth = startingMaxHealth;
        currentHealth = initialHealth;

        // Ưu tiên giữ máu giữa các scene/reload trong phiên chơi
        if (keepHealthBetweenScenes && hasSavedHealth)
        {
            maxHealth = savedMaxHealth;
            currentHealth = Mathf.Clamp(savedCurrentHealth, 0, maxHealth);
            Debug.Log("[Health] Keep health between scenes/respawn: currentHealth=" + currentHealth + ", maxHealth=" + maxHealth);
        }
        // Load game mới/continue từ file save ngoài main menu
        else if (PlayerPrefs.GetInt("ShouldLoadSave", 0) == 1)
        {
            maxHealth = PlayerPrefs.GetFloat("SavedMaxHealth", startingMaxHealth);
            currentHealth = maxHealth; // Load đầy máu từ save
            
            savedMaxHealth = maxHealth;
            savedCurrentHealth = currentHealth;
            hasSavedHealth = true;
            Debug.Log("[SaveSystem] Loaded maxHealth from save: " + maxHealth);
        }
        else if (keepHealthBetweenScenes)
        {
            if (!hasSavedHealth)
            {
                savedCurrentHealth = currentHealth;
                savedMaxHealth = maxHealth;
                hasSavedHealth = true;
            }
        }

        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(float _damage)
    {
        if (dead || invulnerable) return;

        if (damageMode == DamageMode.NormalLevel)
        {
            TakeDamageInNormalLevel();
        }
        else
        {
            TakeDamageInBossLevel(_damage);
        }
    }

    private void TakeDamageInNormalLevel()
    {
        // Màn thường: dính trap/enemy là mất đúng 1 máu tích lũy rồi chết ngay
        currentHealth = Mathf.Clamp(currentHealth - 1, 0, maxHealth);
        SaveHealthState();

        Die();
    }

    private void TakeDamageInBossLevel(float _damage)
    {
        // Màn boss: nhận damage thật, nhưng không chết/respawn nếu vẫn còn máu
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, maxHealth);
        SaveHealthState();

        if (currentHealth > 0)
        {
            if (anim != null)
                anim.SetTrigger("hurt");

            StartCoroutine(Invunerability());

            if (hurtSound != null && SoundManager.instance != null)
                SoundManager.instance.PlaySound(hurtSound);
        }
        else
        {
            Die();
        }
    }

    public void AddHealth(float _value)
    {
        currentHealth += _value;

        if (currentHealth > maxHealth)
        {
            maxHealth = currentHealth;
            
            // [SaveSystem] Lưu maxHealth mới vào PlayerPrefs khi tăng lên
            if (PlayerPrefs.GetInt("SaveExists", 0) == 1)
            {
                PlayerPrefs.SetFloat("SavedMaxHealth", maxHealth);
                PlayerPrefs.Save();
                Debug.Log("[SaveSystem] Saved updated maxHealth: " + maxHealth);
            }
        }

        SaveHealthState();
    }

    public void SetBossLevel(bool isBossLevel)
    {
        damageMode = isBossLevel ? DamageMode.BossLevel : DamageMode.NormalLevel;
    }

    public void SetDamageMode(DamageMode newMode)
    {
        damageMode = newMode;
    }

    private void Die()
    {
        if (dead) return;

        // Register player death for stats tracking (only counts Player deaths, not enemies)
        if (gameObject.CompareTag("Player") && GameStatsManager.Instance != null)
        {
            GameStatsManager.Instance.RegisterDeath();
        }

        foreach (Behaviour component in components)
        {
            if (component != null)
                component.enabled = false;
        }

        if (anim != null)
        {
            anim.SetBool("grounded", true);
            anim.SetTrigger("die");
        }

        dead = true;

        if (gameObject.CompareTag("Enemy"))
        {
            EnemyPatrol patrol = GetComponentInParent<EnemyPatrol>();
            GameObject objectToDestroy = patrol != null ? patrol.gameObject : (transform.parent != null ? transform.parent.gameObject : gameObject);
            Destroy(objectToDestroy, 5f);
        }

        if (deathSound != null && SoundManager.instance != null)
            SoundManager.instance.PlaySound(deathSound);
    }

    // ── Dash iFrames ──────────────────────────────────────────────

    public void ActivateDashIFrames()
    {
        if (dashIFramesDuration <= 0f) return;

        if (dashIFrameCoroutine != null)
        {
            StopCoroutine(dashIFrameCoroutine);
            Physics2D.IgnoreLayerCollision(9, 10, false);
            Physics2D.IgnoreLayerCollision(9, 11, false);
            invulnerable = false;
        }

        dashIFrameCoroutine = StartCoroutine(DashInvulnerability());
    }

    private IEnumerator DashInvulnerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(9, 10, true);
        Physics2D.IgnoreLayerCollision(9, 11, true);

        yield return new WaitForSeconds(dashIFramesDuration);

        Physics2D.IgnoreLayerCollision(9, 10, false);
        Physics2D.IgnoreLayerCollision(9, 11, false);
        invulnerable = false;
        dashIFrameCoroutine = null;
    }

    // ── Hurt iFrames ──────────────────────────────────────────────

    private IEnumerator Invunerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(9, 10, true);
        Physics2D.IgnoreLayerCollision(9, 11, true);

        if (numberOfFlashes <= 0 || iFramesDuration <= 0f)
        {
            yield return new WaitForSeconds(iFramesDuration);
        }
        else
        {
            for (int i = 0; i < numberOfFlashes; i++)
            {
                if (spriteRend != null)
                    spriteRend.color = new Color(1, 0, 0, 0.5f);

                yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));

                if (spriteRend != null)
                    spriteRend.color = Color.white;

                yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
            }
        }

        if (spriteRend != null)
            spriteRend.color = Color.white;

        Physics2D.IgnoreLayerCollision(9, 10, false);
        Physics2D.IgnoreLayerCollision(9, 11, false);
        invulnerable = false;
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }

    // ── Respawn ───────────────────────────────────────────────────

    public void Respawn()
    {
        if (currentHealth <= 0)
            return;

        dead = false;

        // Không hồi đầy máu nữa.
        // currentHealth = maxHealth;  <-- bỏ dòng này để tránh mất logic tích máu

        if (anim != null)
        {
            anim.ResetTrigger("die");
            anim.Play("idle");
        }

        StartCoroutine(Invunerability());

        foreach (Behaviour component in components)
        {
            if (component != null)
                component.enabled = true;
        }
    }

    private void SaveHealthState()
    {
        if (!keepHealthBetweenScenes) return;

        savedCurrentHealth = currentHealth;
        savedMaxHealth = maxHealth;
        hasSavedHealth = true;
    }

    public static void ResetSavedHealth()
    {
        hasSavedHealth = false;
        savedCurrentHealth = 0;
        savedMaxHealth = 0;
        ResetCollectedItems();
    }
}