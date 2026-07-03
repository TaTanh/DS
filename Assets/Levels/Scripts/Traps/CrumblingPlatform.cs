using System.Collections;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour
{
    [Header("Crumble Settings")]
    [SerializeField] private float breakDelay = 0.5f;
    [SerializeField] private float fadeDuration = 0.3f;
    [SerializeField] private float shakeAmount = 0.05f;
    [SerializeField] private float shakeSpeed = 50f;

    private Collider2D platformCollider;
    private SpriteRenderer[] spriteRenderers;
    private Vector3 originalPosition;
    private bool isCrumbling = false;

    private void Awake()
    {
        platformCollider = GetComponent<Collider2D>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        originalPosition = transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isCrumbling) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if the player is standing on top of the platform
            Collider2D playerCollider = collision.collider;
            float playerBottom = playerCollider.bounds.min.y;
            float platformTop = GetPlatformTopY();

            // Threshold of 0.2 units for player landing on top
            if (playerBottom >= platformTop - 0.2f)
            {
                StartCoroutine(CrumbleRoutine());
            }
        }
    }

    private float GetPlatformTopY()
    {
        if (platformCollider != null)
            return platformCollider.bounds.max.y;
        return transform.position.y;
    }

    private IEnumerator CrumbleRoutine()
    {
        isCrumbling = true;

        // 1. Shake phase
        float elapsed = 0f;
        while (elapsed < breakDelay)
        {
            float offsetX = Mathf.Sin(elapsed * shakeSpeed) * shakeAmount;
            transform.position = originalPosition + new Vector3(offsetX, 0f, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Reset position to original before breaking
        transform.position = originalPosition;

        // 2. Disable collider
        if (platformCollider != null)
        {
            platformCollider.enabled = false;
        }

        // 3. Fade out phase
        float fadeElapsed = 0f;
        Color[] originalColors = new Color[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }

        while (fadeElapsed < fadeDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, fadeElapsed / fadeDuration);
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                spriteRenderers[i].color = new Color(originalColors[i].r, originalColors[i].g, originalColors[i].b, alpha);
            }
            fadeElapsed += Time.deltaTime;
            yield return null;
        }

        // 4. Destroy platform
        Destroy(gameObject);
    }
}
