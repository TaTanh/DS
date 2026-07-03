using UnityEngine;

/// <summary>
/// Spawn projectile khi boss cast spell.
/// Gọi SpawnSpell() từ Animation Event trong clip "Spell".
/// </summary>
public class BossSpellCaster : MonoBehaviour
{
    [Header("Projectile")]
    public GameObject spellPrefab;
    public Transform  spawnPoint;   // gắn vào tay/gậy của boss
    public float      projectileSpeed = 8f;

    [Header("Multi-shot")]
    public int   normalShotCount = 1;
    public int   enragedShotCount = 3;
    public float spreadAngle = 20f;

    NBoss boss;
    Transform player;
    Animator animator;

    void Awake()
    {
        boss   = GetComponent<NBoss>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    public void SpawnSpell()
    {
        if (spellPrefab == null || spawnPoint == null) return;

        // Nếu boss ở stage "enraged" thì bắn nhiều đạn hơn
        bool isEnraged = animator.GetBool("enraged");
        int count = isEnraged ? enragedShotCount : normalShotCount;

        Vector2 baseDir = player != null
            ? ((Vector2)(player.position - spawnPoint.position)).normalized
            : (Vector2)transform.right;

        float startAngle = -(count - 1) * spreadAngle * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float angle = startAngle + i * spreadAngle;
            Vector2 dir = Rotate(baseDir, angle);

            GameObject proj = Instantiate(spellPrefab, spawnPoint.position, Quaternion.identity);
            var projectileObj = proj.GetComponent<BossProjectile>();
            if (projectileObj != null)
            {
                // Lấy damage từ đòn spell trong WeaponBoss
                int damage = GetComponent<WeaponBoss>().spellDamage;
                projectileObj.Init(dir, damage);
            }

            // Xoay sprite đạn theo hướng bay
            float deg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            proj.transform.rotation = Quaternion.Euler(0, 0, deg);

            // Tự hủy sau 5 giây nếu không trúng gì
            Destroy(proj, 5f);
        }
    }

    static Vector2 Rotate(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
        return new Vector2(cos * v.x - sin * v.y, sin * v.x + cos * v.y);
    }
}
