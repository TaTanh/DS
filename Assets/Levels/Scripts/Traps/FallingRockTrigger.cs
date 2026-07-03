using System.Collections;
using UnityEngine;

public class FallingRockTrigger : MonoBehaviour
{
    [SerializeField] private FallingRockTrap[] rocksToFall;
    [SerializeField] private TippingPillarTrap tippingPillar;
    [SerializeField] private bool triggerOnlyOnce = false;

    private bool triggered;

    public bool IsTriggered => triggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggerOnlyOnce && triggered) return;
        if (!collision.CompareTag("Player")) return;

        Trigger();
    }

    public void Trigger()
    {
        triggered = true;

        foreach (FallingRockTrap rock in rocksToFall)
        {
            if (rock != null)
                rock.ActivateTrap();
        }

        if (tippingPillar != null)
        {
            tippingPillar.ActivateTrap();
        }
    }

    public bool AreRocksActive()
    {
        foreach (FallingRockTrap rock in rocksToFall)
        {
            if (rock != null && rock.IsActivated)
                return true;
        }
        if (tippingPillar != null && tippingPillar.IsActivated)
        {
            return true;
        }
        return false;
    }
}