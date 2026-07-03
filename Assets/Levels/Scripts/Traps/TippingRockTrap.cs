using System.Collections;
using UnityEngine;

public class TippingRockTrap : MonoBehaviour
{
    [Header("Fall Settings")]
    [SerializeField] private float gravityScaleWhenFall = 3f;
    [SerializeField] private float fallDelay = 0.1f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Damage")]
    [SerializeField] private float damage = 1f;
    [SerializeField] private float minFallSpeedToDamage = 0.2f;
    [SerializeField] private bool damageOnlyOncePerFall = true;

    [Header("Rotation")]
    [SerializeField] private float minRotationSpeed = -100f;
    [SerializeField] private float maxRotationSpeed = 100f;

    private Rigidbody2D rb;
    private bool activated;
    private bool isFalling;
    private bool hasDamagedPlayer;
    private Vector3 startPosition;
    private Quaternion startRotation;

    public bool IsActivated => activated;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        startPosition = transform.position;
        startRotation = transform.rotation;

        PrepareRock();
    }

    private void OnEnable()
    {
        PrepareRock();
    }

    private void PrepareRock()
    {
        activated = false;
        isFalling = false;
        hasDamagedPlayer = false;

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;

        transform.position = startPosition;
        transform.rotation = startRotation;
    }

    public void ActivateTrap()
    {
        if (activated) return;

        activated = true;
        StartCoroutine(FallRoutine());
    }

    private IEnumerator FallRoutine()
    {
        yield return new WaitForSeconds(fallDelay);

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravityScaleWhenFall;
        
        // Add random rotation speed/angular velocity
        rb.angularVelocity = Random.Range(minRotationSpeed, maxRotationSpeed);
        
        isFalling = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
        HandleGroundCollision(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
        HandleGroundCollision(collision);
    }

    private void TryDamagePlayer(GameObject hitObject)
    {
        if (!isFalling) return;

        // Only damage when falling downwards
        if (rb.linearVelocity.y > -minFallSpeedToDamage) return;

        if (damageOnlyOncePerFall && hasDamagedPlayer) return;

        Health playerHealth = hitObject.GetComponentInParent<Health>();

        if (playerHealth == null) return;

        playerHealth.TakeDamage(damage);
        hasDamagedPlayer = true;
    }

    private void HandleGroundCollision(Collision2D collision)
    {
        if (!isFalling) return;

        // Check if collision object is in groundLayer
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            if (collision.contactCount > 0)
            {
                Vector2 normal = collision.GetContact(0).normal;
                if (normal.y > 0.5f) // Surface facing upwards (floor)
                {
                    FreezeRock();
                }
            }
        }
    }

    private void FreezeRock()
    {
        isFalling = false;
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }
}
