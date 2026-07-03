using System.Collections;
using UnityEngine;

public class FlyingRockTrap : MonoBehaviour
{
    [Header("Fly Settings")]
    [SerializeField] private Vector2 flyDirection = Vector2.left;
    [SerializeField] private float flySpeed = 8f;
    [SerializeField] private float flyDelay = 0.1f;
    [SerializeField] private float resetAfterSeconds = 3f;

    [Header("Damage")]
    [SerializeField] private float damage = 1f;
    [SerializeField] private bool damageOnlyOncePerFly = true;

    [Header("Optional Rotation")]
    [SerializeField] private bool rotateWhileFlying = true;
    [SerializeField] private float angularVelocity = 360f;

    [Header("Custom Stop Settings")]
    [SerializeField] private bool stopAtX = false;
    [SerializeField] private float stopAtXVal = 17f;
    [SerializeField] private Transform stopAtTransform;

    private Rigidbody2D rb;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector2 originalFlyDirection;
    private Coroutine flyCoroutine;

    private bool activated;
    private bool hasDamagedPlayer;
    private bool isHoveringWaitingForPayback;

    public bool IsHoveringWaitingForPayback => isHoveringWaitingForPayback;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        startPosition = transform.position;
        startRotation = transform.rotation;
        originalFlyDirection = flyDirection;

        PrepareRock();
    }

    private void OnDisable()
    {
        if (flyCoroutine != null)
        {
            StopCoroutine(flyCoroutine);
            flyCoroutine = null;
        }
        PrepareRock();
    }

    private void PrepareRock()
    {
        activated = false;
        hasDamagedPlayer = false;
        isHoveringWaitingForPayback = false;
        flyDirection = originalFlyDirection;

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = startPosition;
        transform.rotation = startRotation;
    }

    public void ActivateFlyRock()
    {
        if (activated) return;

        activated = true;
        flyCoroutine = StartCoroutine(FlyRoutine());
    }

    private IEnumerator FlyRoutine()
    {
        yield return new WaitForSeconds(flyDelay);

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        Vector2 finalDirection = flyDirection.normalized;
        rb.linearVelocity = finalDirection * flySpeed;

        if (rotateWhileFlying)
        {
            rb.angularVelocity = angularVelocity;
        }

        yield return new WaitForSeconds(resetAfterSeconds);

        PrepareRock();
    }

    private void FixedUpdate()
    {
        if (activated && (stopAtX || stopAtTransform != null) && !isHoveringWaitingForPayback)
        {
            float targetX = stopAtTransform != null ? stopAtTransform.position.x : stopAtXVal;
            if (flyDirection.x > 0f && transform.position.x >= targetX)
            {
                StopAndHover(targetX);
            }
            else if (flyDirection.x < 0f && transform.position.x <= targetX)
            {
                StopAndHover(targetX);
            }
        }
    }

    private void StopAndHover(float targetX)
    {
        isHoveringWaitingForPayback = true;
        if (flyCoroutine != null)
        {
            StopCoroutine(flyCoroutine);
            flyCoroutine = null;
        }

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.position = new Vector3(targetX, transform.position.y, transform.position.z);
    }

    public void TriggerPayback()
    {
        if (!isHoveringWaitingForPayback) return;
        isHoveringWaitingForPayback = false;

        flyDirection = Vector2.left;
        rb.linearVelocity = flyDirection.normalized * flySpeed;
        if (rotateWhileFlying)
        {
            rb.angularVelocity = -angularVelocity;
        }

        flyCoroutine = StartCoroutine(PaybackFlyRoutine());
    }

    private IEnumerator PaybackFlyRoutine()
    {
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
        if (isHoveringWaitingForPayback) return;

        if (damageOnlyOncePerFly && hasDamagedPlayer) return;

        Health playerHealth = hitObject.GetComponentInParent<Health>();

        if (playerHealth == null) return;

        playerHealth.TakeDamage(damage);
        hasDamagedPlayer = true;
    }
}