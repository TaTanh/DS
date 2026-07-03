using System.Collections;
using UnityEngine;

public class HealthCollectibleEvade : MonoBehaviour
{
    [Header("Player Detection")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private float detectRange = 3f;

    [Header("Evade Settings")]
    [SerializeField] private int maxEvadeTimes = 2;
    [SerializeField] private float minEvadeDistance = 2f;
    [SerializeField] private float maxEvadeDistance = 4f;
    [SerializeField] private float moveSpeed = 5f;

    [Header("Random Movement")]
    [SerializeField] private bool randomizeDirection = true;
    [SerializeField] private float randomAngleRange = 70f;

    [Header("Curved Path")]
    [SerializeField] private bool useCurvedPath = true;
    [SerializeField] private float curveStrength = 0.5f;

    private Transform player;
    private bool isMoving;
    private int evadeCount;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (player == null) return;
        if (isMoving) return;
        if (evadeCount >= maxEvadeTimes) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectRange)
        {
            StartCoroutine(EvadeFromPlayer());
        }
    }

    private IEnumerator EvadeFromPlayer()
    {
        isMoving = true;
        evadeCount++;

        Vector2 startPos = transform.position;

        Vector2 awayDirection = ((Vector2)transform.position - (Vector2)player.position).normalized;

        if (awayDirection == Vector2.zero)
        {
            awayDirection = Random.insideUnitCircle.normalized;
        }

        if (randomizeDirection)
        {
            float randomAngle = Random.Range(-randomAngleRange, randomAngleRange);
            awayDirection = RotateVector(awayDirection, randomAngle);
        }

        float evadeDistance = Random.Range(minEvadeDistance, maxEvadeDistance);
        Vector2 targetPos = startPos + awayDirection * evadeDistance;

        Vector2 perpendicular = new Vector2(-awayDirection.y, awayDirection.x);
        float randomCurveSide = Random.value > 0.5f ? 1f : -1f;

        float journey = 0f;
        float totalDistance = Vector2.Distance(startPos, targetPos);

        while (journey < totalDistance)
        {
            journey += moveSpeed * Time.deltaTime;

            float t = Mathf.Clamp01(journey / totalDistance);

            Vector2 currentPos = Vector2.Lerp(startPos, targetPos, t);

            if (useCurvedPath)
            {
                float curveOffset = Mathf.Sin(t * Mathf.PI) * curveStrength * randomCurveSide;
                currentPos += perpendicular * curveOffset;
            }

            transform.position = currentPos;

            yield return null;
        }

        transform.position = targetPos;
        isMoving = false;
    }

    private Vector2 RotateVector(Vector2 vector, float angle)
    {
        float rad = angle * Mathf.Deg2Rad;

        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        return new Vector2(
            vector.x * cos - vector.y * sin,
            vector.x * sin + vector.y * cos
        ).normalized;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}