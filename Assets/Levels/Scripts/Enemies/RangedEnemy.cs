using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    [Header("Attack Parameters")]
    [SerializeField] private float attackCooldown;
    [SerializeField] private float range;
    [SerializeField] private int damage;
    [SerializeField] private float verticalDetectionRange = 2f;

    [Header("Ranged Attack")]
    [SerializeField] private Transform firepoint;
    [SerializeField] private GameObject[] fireballs;

    [Header("Collider Parameters")]
    [SerializeField] private float colliderDistance;
    [SerializeField] private BoxCollider2D boxCollider;

    [Header("Player Layer")]
    [SerializeField] private LayerMask playerLayer;
    [Header("Pebble sound")]
    [SerializeField] private AudioClip pebbleSound;
    private float cooldownTimer = Mathf.Infinity;

    //References
    private Animator anim;
    private EnemyPatrol enemyPatrol;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        enemyPatrol = GetComponentInParent<EnemyPatrol>();
    }

    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        //Attack only when player in sight?
        if (PlayerInSight())
        {
            FacePlayer();

            if (cooldownTimer >= attackCooldown)
            {
                cooldownTimer = 0;
                anim.SetTrigger("Attack 3");
            }
        }

        if (enemyPatrol != null)
            enemyPatrol.enabled = !PlayerInSight();
    }

    private void FacePlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(boxCollider.bounds.center, range, playerLayer);
        if (hit != null)
        {
            float directionToPlayer = hit.transform.position.x - transform.position.x;
            if (directionToPlayer != 0)
            {
                float facingDir = Mathf.Sign(directionToPlayer);
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * facingDir, transform.localScale.y, transform.localScale.z);
            }
        }
    }

    private void RangedAttack()
    {
        if (pebbleSound != null && SoundManager.instance != null)
            SoundManager.instance.PlaySound(pebbleSound);
        cooldownTimer = 0;
        fireballs[FindFireball()].transform.position = firepoint.position;
        fireballs[FindFireball()].GetComponent<EnemyProjectile>().ActivateProjectile();
    }
    private int FindFireball()
    {
        for (int i = 0; i < fireballs.Length; i++)
        {
            if (!fireballs[i].activeInHierarchy)
                return i;
        }
        return 0;
    }

    private bool PlayerInSight()
    {
        if (boxCollider == null) return false;
        Collider2D hit = Physics2D.OverlapCircle(boxCollider.bounds.center, range, playerLayer);
        if (hit == null) return false;
        return Mathf.Abs(hit.transform.position.y - transform.position.y) <= verticalDetectionRange;
    }
    public float Range => range;

    public bool IsPlayerInSight()
    {
        return PlayerInSight();
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (boxCollider != null)
        {
            Gizmos.DrawWireSphere(boxCollider.bounds.center, range);
        }
    }
#endif
}