using System.Collections;
using UnityEngine;

public class TippingWallTrap : MonoBehaviour
{
    [Header("Fall Settings")]
    [SerializeField] private float fallDelay = 1.0f;
    [SerializeField] private float fallDuration = 0.8f;
    [SerializeField] private float targetAngle = 90f; // Rotate 90 degrees counter-clockwise (tipping to the left)

    [Header("Damage Settings")]
    [SerializeField] private float damage = 1.0f;
    [SerializeField] private bool damageOnlyOnce = true;
    [SerializeField] private AudioClip fallSound;

    private bool activated = false;
    private bool isFalling = false;
    private bool hasDamagedPlayer = false;

    private Quaternion startRotation;
    private Quaternion targetRotation;

    private void Awake()
    {
        startRotation = transform.rotation;
        targetRotation = Quaternion.Euler(0, 0, targetAngle);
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
        transform.rotation = startRotation;
    }
}
