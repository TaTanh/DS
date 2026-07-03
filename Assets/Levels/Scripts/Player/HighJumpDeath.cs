using UnityEngine;

public class HighJumpDeath : MonoBehaviour
{
    [SerializeField] private float fixedDeathY = 15f;
    [SerializeField] private bool onlyDieWhenGoingUp = true;
    [SerializeField] private Rigidbody2D rb;

    public void SetFixedDeathY(float newY)
    {
        fixedDeathY = newY;
    }

    private bool hasDied = false;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (hasDied) return;

        bool isTooHigh = transform.position.y >= fixedDeathY;
        bool isGoingUp = rb == null || rb.linearVelocity.y > 0.1f;

        if (isTooHigh && (!onlyDieWhenGoingUp || isGoingUp))
        {
            DieByJumpingTooHigh();
        }
    }

    private void DieByJumpingTooHigh()
    {
        hasDied = true;

        Health health = GetComponent<Health>();
        if (health != null)
        {
            // Gây damage bằng currentHealth để chết ngay
            health.TakeDamage(health.currentHealth);
        }
    }
}