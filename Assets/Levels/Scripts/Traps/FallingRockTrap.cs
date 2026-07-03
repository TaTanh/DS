using System.Collections;
using UnityEngine;

public class FallingRockTrap : MonoBehaviour
{
    [Header("Fall Settings")]
    [SerializeField] private float gravityScaleWhenFall = 3f;
    [SerializeField] private float fallDelay = 0.1f;
    [SerializeField] private float resetAfterSeconds = 3f;

    [Header("Damage")]
    [SerializeField] private float damage = 1f;
    [SerializeField] private float minFallSpeedToDamage = 0.2f;
    [SerializeField] private bool damageOnlyOncePerFall = true;

    private Rigidbody2D rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private bool activated;
    public bool IsActivated => activated;
    private bool hasDamagedPlayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        startPosition = transform.position;
        startRotation = transform.rotation;

        PrepareRock();
    }

    private void PrepareRock()
    {
        activated = false;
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

        yield return new WaitForSeconds(resetAfterSeconds);

        PrepareRock();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryDamagePlayer(collision.gameObject);
    }

    private void TryDamagePlayer(GameObject hitObject)
    {
        if (!activated) return;

        // Chỉ gây damage khi đá đang thật sự rơi xuống
        if (rb.linearVelocity.y > -minFallSpeedToDamage) return;

        if (damageOnlyOncePerFall && hasDamagedPlayer) return;

        Health playerHealth = hitObject.GetComponentInParent<Health>();

        if (playerHealth == null) return;

        playerHealth.TakeDamage(damage);
        hasDamagedPlayer = true;
    }
}