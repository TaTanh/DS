using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Level3EnemyAI : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 2.5f;

    [Header("Obstacle Detection")]
    [SerializeField] private float wallCheckDistance = 0.7f;
    [SerializeField] private LayerMask groundLayers;

    private Rigidbody2D rb;
    private Animator anim;
    private BoxCollider2D boxCollider;
    private Transform player;
    private Health playerHealth;
    
    private MeleeEnemy meleeEnemy;
    private RangedEnemy rangedEnemy;

    private Vector3 initialScale;
    private bool isStopped = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        initialScale = transform.localScale;

        meleeEnemy = GetComponent<MeleeEnemy>();
        rangedEnemy = GetComponent<RangedEnemy>();

        // Set default Ground layers (layer 6 is Ground, layer 7 is Wall)
        if (groundLayers.value == 0)
        {
            groundLayers = (1 << 6) | (1 << 7);
        }
    }

    private void Start()
    {
        FindPlayer();
        if (rb != null)
        {
            rb.gravityScale = 0f; // Disable Unity physics gravity so they don't fall through trigger ground
        }
    }

    private void FindPlayer()
    {
        GameObject playerGO = GameObject.FindWithTag("Player");
        if (playerGO != null)
        {
            player = playerGO.transform;
            playerHealth = playerGO.GetComponent<Health>();
        }
    }

    private void Update()
    {
        if (player == null || playerHealth == null)
        {
            FindPlayer();
            if (player == null)
            {
                StopMovement();
                HandleManualGravity();
                return;
            }
        }

        // If player is dead, don't chase
        if (playerHealth.currentHealth <= 0)
        {
            StopMovement();
            HandleManualGravity();
            return;
        }

        // Check if the enemy is in attack range and player is in sight
        bool canAttack = false;
        if (meleeEnemy != null && meleeEnemy.IsPlayerInSight())
        {
            canAttack = true;
        }
        else if (rangedEnemy != null && rangedEnemy.IsPlayerInSight())
        {
            canAttack = true;
        }

        if (canAttack)
        {
            StopMovement();
            HandleManualGravity();
            return;
        }

        // Chase Player
        float directionX = player.position.x - transform.position.x;
        int direction = (directionX > 0) ? 1 : -1;

        // Turn to face the player
        transform.localScale = new Vector3(Mathf.Abs(initialScale.x) * direction, initialScale.y, initialScale.z);

        // Perform obstacle checks
        // 1. Check for wall ahead (horizontal raycast from center)
        Vector2 checkOrigin = transform.position;
        RaycastHit2D wallHit = Physics2D.Raycast(checkOrigin, Vector2.right * direction, wallCheckDistance, groundLayers);
        bool hasWallAhead = wallHit.collider != null;

        // Move if path is clear (no wall)
        if (!hasWallAhead)
        {
            isStopped = false;
            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
            if (anim != null)
            {
                anim.SetBool("Run", true);
            }
        }
        else
        {
            StopMovement();
        }

        // Always handle gravity simulation
        HandleManualGravity();
    }

    private void StopMovement()
    {
        if (isStopped) return;
        isStopped = true;
        
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        if (anim != null)
        {
            anim.SetBool("Run", false);
        }
    }

    private float GetFeetY()
    {
        if (boxCollider == null) return transform.position.y;
        
        // Calculate feet Y based on local offset and size, multiplied by scale
        float localOffset = boxCollider.offset.y - boxCollider.size.y / 2f;
        float worldOffset = localOffset * transform.lossyScale.y;
        return transform.position.y + worldOffset;
    }

    private void HandleManualGravity()
    {
        if (rb == null || boxCollider == null) return;

        float feetY = GetFeetY();
        // Start raycast 0.5f above feet to ensure we start in the air above the floor/platform
        Vector2 rayStart = new Vector2(transform.position.x, feetY + 0.5f);
        RaycastHit2D hit = Physics2D.Raycast(rayStart, Vector2.down, 25f, groundLayers);

        if (hit.collider != null)
        {
            float groundY = hit.point.y;
            float distanceToGround = feetY - groundY;

            if (distanceToGround > 0.05f)
            {
                // In the air: simulate downward gravity fall
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, -6f);
            }
            else
            {
                // On ground: stop downward velocity and snap feet to ground Y
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                if (Mathf.Abs(distanceToGround) > 0.01f)
                {
                    transform.position = new Vector3(transform.position.x, transform.position.y - distanceToGround, transform.position.z);
                }
            }
        }
        else
        {
            // Safety fall
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -6f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        int direction = (transform.localScale.x > 0) ? 1 : -1;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * direction * wallCheckDistance);
    }
}
