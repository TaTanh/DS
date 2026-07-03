using UnityEngine;

public class Room2FallingPlatform : MonoBehaviour
{
    [Header("Fall Settings")]
    [SerializeField] private float gravityScaleWhenFall = 3f;
    [SerializeField] private float fallDelay = 0.1f;

    private Rigidbody2D rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private bool isFalling;
    private bool hasKilledPlayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        startRotation = transform.rotation;

        ResetPlatform();
    }

    private void OnDisable()
    {
        ResetPlatform();
    }

    public void TriggerFall()
    {
        if (isFalling) return;
        isFalling = true;
        StartCoroutine(FallRoutine());
    }

    private System.Collections.IEnumerator FallRoutine()
    {
        yield return new WaitForSeconds(fallDelay);
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = gravityScaleWhenFall;
    }

    private void ResetPlatform()
    {
        isFalling = false;
        hasKilledPlayer = false;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        transform.position = startPosition;
        transform.rotation = startRotation;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryKillPlayer(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryKillPlayer(collision.gameObject);
    }

    private void TryKillPlayer(GameObject hitObject)
    {
        if (!isFalling || hasKilledPlayer) return;

        if (rb != null && rb.linearVelocity.y > -0.2f) return;

        Health playerHealth = hitObject.GetComponentInParent<Health>();
        if (playerHealth != null)
        {
            hasKilledPlayer = true;
            playerHealth.TakeDamage(999f); // Kill player instantly
        }
    }
}
