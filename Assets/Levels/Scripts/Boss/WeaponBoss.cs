using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponBoss : MonoBehaviour
{
    [Header("Attack 1 Settings")]
    public int attackDamage = 1;
    public int enragedAttackDamage = 2;
    public float attackCooldown = 2f;
    private float nextAttackTime = 0f;

    [Header("Attack 1 Hitbox & Range")]
    public float attackTriggerRange = 3f;
    public Vector3 attackTriggerOffset;
    public Vector3 attackOffset;
    public float attackRange = 1f;
    public LayerMask attackMask;

    [Header("Attack 1 Enraged Hitbox & Range")]
    public float enragedAttackTriggerRange = 4f;
    public Vector3 enragedAttackTriggerOffset;
    public Vector3 enragedAttackOffset;
    public float enragedAttackRange = 1.5f;

    [Header("Spell Attack Settings")]
    public int spellDamage = 1;
    public float spellCooldown = 5f;

    [Tooltip("Boss only casts spell if player is farther than this.")]
    public float spellMinRange = 4f;

    [Tooltip("Boss only casts spell if player is closer than this.")]
    public float spellMaxRange = 9f;

    public GameObject spellPrefab;
    [Tooltip("Khoảng cách Object được spawn ra tính từ vị trí của Player")]
    public Vector3 spellSpawnOffset = new Vector3(0, 3f, 0);

    [Tooltip("Khoảng thời gian delay giữa các lần cast liên tiếp (khi enrage)")]
    public float enragedCastDelay = 0.5f;
    public int enragedCastCount = 3;

    public bool isMultiCasting = false; // Cờ theo dõi xem boss có đang trong chuỗi cast liên tiếp không

    [Header("Audio")]
    public AudioClip attackSound;
    public AudioClip spellSound;

    private float nextSpellTime = 0f;
    private Transform spellTarget;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // =========================
    // ATTACK 1: MELEE
    // =========================

    public void TryAttack()
    {
        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            animator.SetTrigger("attackTrigger");
        }
    }

    public void Attack()
    {
        if (attackSound != null) SoundManager.instance.PlaySound(attackSound);
        DealMeleeDamage(attackDamage, false);
    }

    public void EnragedAttack()
    {
        if (attackSound != null) SoundManager.instance.PlaySound(attackSound);
        DealMeleeDamage(enragedAttackDamage, true);
    }

    private void DealMeleeDamage(int damage, bool isEnraged)
    {
        Vector3 offset = isEnraged ? enragedAttackOffset : attackOffset;
        float range = isEnraged ? enragedAttackRange : attackRange;

        Vector3 pos = transform.position;
        pos += transform.right * offset.x;
        pos += transform.up * offset.y;

        Collider2D colInfo = Physics2D.OverlapCircle(pos, range, attackMask);

        if (colInfo != null)
        {
            Health playerHealth = colInfo.GetComponent<Health>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }

    // =========================
    // ATTACK 2: SPELL
    // =========================

    public bool IsPlayerInSpellRange(Transform target)
    {
        if (target == null) return false;

        float distance = Vector2.Distance(transform.position, target.position);
        return distance >= spellMinRange && distance <= spellMaxRange;
    }

    public bool CanCastSpell(Transform target)
    {
        if (target == null) return false;
        if (!IsPlayerInSpellRange(target)) return false;
        if (Time.time < nextSpellTime) return false;

        return true;
    }

    public bool TryCastSpell(Transform target)
    {
        if (!CanCastSpell(target)) return false;

        spellTarget = target;
        nextSpellTime = Time.time + spellCooldown;

        animator.SetTrigger("castTrigger");

        return true;
    }

    // Put this as an Animation Event inside your spell animation.
    public void CastSpell()
    {
        StartCoroutine(CastSpellRoutine());
    }

    private IEnumerator CastSpellRoutine()
    {
        isMultiCasting = true;
        
        bool isEnraged = animator.GetBool("enraged");
        int castCount = isEnraged ? enragedCastCount : 1;

        for (int i = 0; i < castCount; i++)
        {
            if (spellSound != null) SoundManager.instance.PlaySound(spellSound);

            if (spellPrefab == null)
            {
                Debug.LogWarning("Spell Prefab is missing on WeaponBoss.");
                break;
            }

            if (spellTarget == null)
            {
                Debug.LogWarning("Spell Target is missing.");
                break;
            }

            // Spawn effect at an offset relative to the player
            Vector3 spawnPosition = spellTarget.position + spellSpawnOffset;
            GameObject spellObj = Instantiate(spellPrefab, spawnPosition, Quaternion.identity);
            
            BossSpellObject bossSpell = spellObj.GetComponent<BossSpellObject>();
            if (bossSpell != null)
            {
                bossSpell.Init(spellDamage);
            }

            // Đợi một khoảng thời gian trước khi cast lần tiếp theo (nếu chưa phải là lần cuối)
            if (i < castCount - 1)
            {
                yield return new WaitForSeconds(enragedCastDelay);
            }
        }

        isMultiCasting = false;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 pos = transform.position;
        pos += transform.right * attackOffset.x;
        pos += transform.up * attackOffset.y;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pos, attackRange);

        // Draw Enraged Hitbox
        Vector3 enragedPos = transform.position;
        enragedPos += transform.right * enragedAttackOffset.x;
        enragedPos += transform.up * enragedAttackOffset.y;
        Gizmos.color = new Color(1f, 0.5f, 0f); // Orange
        Gizmos.DrawWireSphere(enragedPos, enragedAttackRange);

        // Draw normal attack trigger center & range
        Vector3 triggerPos = transform.position;
        triggerPos += transform.right * attackTriggerOffset.x;
        triggerPos += transform.up * attackTriggerOffset.y;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(triggerPos, attackTriggerRange);

        // Draw Enraged Trigger center & range
        Vector3 enragedTriggerPos = transform.position;
        enragedTriggerPos += transform.right * enragedAttackTriggerOffset.x;
        enragedTriggerPos += transform.up * enragedAttackTriggerOffset.y;
        Gizmos.color = new Color(0.75f, 0.75f, 0f); // Dark Yellow
        Gizmos.DrawWireSphere(enragedTriggerPos, enragedAttackTriggerRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, spellMaxRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, spellMinRange);
    }
}