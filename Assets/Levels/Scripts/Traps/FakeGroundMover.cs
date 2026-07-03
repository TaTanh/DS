using System.Collections;
using UnityEngine;

public class FakeGroundMover : MonoBehaviour
{
    [SerializeField] private Transform[] targetObjects;
    [SerializeField] private Vector3 moveOffset = new Vector3(3f, 0f, 0f);
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private bool triggerOnlyOnce = true;

    private bool triggered = false;
    private Vector3[] startPositions;

    private void Awake()
    {
        if (targetObjects != null)
        {
            startPositions = new Vector3[targetObjects.Length];
            for (int i = 0; i < targetObjects.Length; i++)
            {
                if (targetObjects[i] != null)
                {
                    startPositions[i] = targetObjects[i].localPosition;
                }
            }
        }
    }

    private void OnEnable()
    {
        ResetMover();
    }

    public void TriggerMove()
    {
        if (triggerOnlyOnce && triggered) return;
        triggered = true;

        StopAllCoroutines();
        StartCoroutine(MoveRoutine());
    }

    private IEnumerator MoveRoutine()
    {
        if (duration <= 0f)
        {
            for (int i = 0; i < targetObjects.Length; i++)
            {
                if (targetObjects[i] != null)
                {
                    targetObjects[i].localPosition = startPositions[i] + moveOffset;
                }
            }
            yield break;
        }

        float elapsed = 0f;
        Vector3[] currentPositions = new Vector3[targetObjects.Length];
        for (int i = 0; i < targetObjects.Length; i++)
        {
            if (targetObjects[i] != null)
            {
                currentPositions[i] = targetObjects[i].localPosition;
            }
        }

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = Mathf.SmoothStep(0f, 1f, t); // Smooth easing

            for (int i = 0; i < targetObjects.Length; i++)
            {
                if (targetObjects[i] != null)
                {
                    targetObjects[i].localPosition = Vector3.Lerp(currentPositions[i], startPositions[i] + moveOffset, t);
                }
            }
            yield return null;
        }

        for (int i = 0; i < targetObjects.Length; i++)
        {
            if (targetObjects[i] != null)
            {
                targetObjects[i].localPosition = startPositions[i] + moveOffset;
            }
        }
    }

    public void ResetMover()
    {
        triggered = false;
        StopAllCoroutines();
        if (targetObjects != null && startPositions != null)
        {
            for (int i = 0; i < targetObjects.Length; i++)
            {
                if (targetObjects[i] != null && i < startPositions.Length)
                {
                    targetObjects[i].localPosition = startPositions[i];
                }
            }
        }
    }
}
