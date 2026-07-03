using UnityEngine;

public class FakeGroundMoverTrigger : MonoBehaviour
{
    [SerializeField] private FakeGroundMover mover;
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggerOnlyOnce && triggered) return;
        if (!collision.CompareTag("Player")) return;

        triggered = true;
        if (mover != null)
        {
            mover.TriggerMove();
        }
    }

    private void OnEnable()
    {
        triggered = false;
    }
}
