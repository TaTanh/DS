using UnityEngine;

public class TippingWallTrigger : MonoBehaviour
{
    [SerializeField] private TippingWallTrap tippingWall;
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggerOnlyOnce && triggered) return;
        if (!collision.CompareTag("Player")) return;

        triggered = true;
        if (tippingWall != null)
        {
            tippingWall.ActivateTrap();
        }
    }

    public void ResetTrigger()
    {
        triggered = false;
    }
}
