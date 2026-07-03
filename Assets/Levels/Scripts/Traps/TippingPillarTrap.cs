using System.Collections;
using UnityEngine;

public class TippingPillarTrap : MonoBehaviour
{
    [Header("Fall Settings")]
    [SerializeField] private float fallDelay = 0.1f;
    [SerializeField] private float fallDuration = 0.8f;
    [SerializeField] private float startAngle = 90f;
    [SerializeField] private float targetAngle = 0f;

    [Header("Damage Settings")]
    [SerializeField] private float damage = 1.0f;
    [SerializeField] private bool damageOnlyOnce = true;
    [SerializeField] private AudioClip fallSound;

    private Rigidbody2D rb;
    private bool activated = false;
    private bool isFalling = false;
    private bool hasDamagedPlayer = false;

    private Quaternion startRotation;
    private Quaternion targetRotation;

    public bool IsActivated => activated;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        startRotation = Quaternion.Euler(0, 0, startAngle);
        targetRotation = Quaternion.Euler(0, 0, targetAngle);
        transform.rotation = startRotation;
    }

    private void OnEnable()
    {
        ResetTrap();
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

        isFalling = true;
        float elapsed = 0f;
        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, elapsed / fallDuration);
            yield return null;
        }

        transform.rotation = targetRotation;
        isFalling = false;

        if (fallSound != null && SoundManager.instance != null)
        {
            SoundManager.instance.PlaySound(fallSound);
        }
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
        if (!activated || !isFalling) return;
        if (damageOnlyOnce && hasDamagedPlayer) return;

        Health playerHealth = hitObject.GetComponentInParent<Health>();
        if (playerHealth == null) return;

        playerHealth.TakeDamage(damage);
        hasDamagedPlayer = true;
    }

    public void ResetTrap()
    {
        activated = false;
        isFalling = false;
        hasDamagedPlayer = false;
        
        startRotation = Quaternion.Euler(0, 0, startAngle);
        targetRotation = Quaternion.Euler(0, 0, targetAngle);
        transform.rotation = startRotation;
        
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}
