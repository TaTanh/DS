using UnityEngine;

public class PaybackTrigger : MonoBehaviour
{
    [SerializeField] private FlyingRockTrap rockToPayback;
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggerOnlyOnce && triggered) return;
        if (!collision.CompareTag("Player")) return;

        if (rockToPayback != null)
        {
            triggered = true;
            rockToPayback.ActivateFlyRock();
        }
    }

    private void OnDisable()
    {
        triggered = false;
    }
}
