using System.Collections;
using UnityEngine;

public class FlyingRockTrigger : MonoBehaviour
{
    [SerializeField] private FlyingRockTrap[] rocksToFly;
    [SerializeField] private bool triggerOnlyOnce = false;

    [Header("Sequence Settings")]
    [SerializeField] private FallingRockTrigger previousTrigger;
    [SerializeField] private float delayAfterPreviousSeconds = 1.5f;

    private bool triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggerOnlyOnce && triggered) return;
        if (!collision.CompareTag("Player")) return;

        triggered = true;

        if (previousTrigger != null && !previousTrigger.IsTriggered)
        {
            StartCoroutine(SequenceTriggerRoutine());
        }
        else
        {
            TriggerRocks();
        }
    }

    private IEnumerator SequenceTriggerRoutine()
    {
        if (previousTrigger != null)
        {
            previousTrigger.Trigger();
        }

        float timer = 0f;
        while (previousTrigger != null && previousTrigger.AreRocksActive() && timer < delayAfterPreviousSeconds)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (timer < delayAfterPreviousSeconds)
        {
            yield return new WaitForSeconds(delayAfterPreviousSeconds - timer);
        }

        TriggerRocks();
    }

    private void TriggerRocks()
    {
        foreach (FlyingRockTrap rock in rocksToFly)
        {
            if (rock != null)
            {
                rock.ActivateFlyRock();
            }
        }
    }
}