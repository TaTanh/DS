using UnityEngine;

public class Room2PlatformTrigger : MonoBehaviour
{
    [SerializeField] private Room2FallingPlatform platformToDrop;
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggerOnlyOnce && triggered) return;
        if (!collision.CompareTag("Player")) return;

        if (platformToDrop != null)
        {
            triggered = true;
            platformToDrop.TriggerFall();
        }
    }

    private void OnDisable()
    {
        triggered = false;
    }
}
