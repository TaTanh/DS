using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float speed = 8f;
    public float lifeTime = 5f;
    public LayerMask hitMask;

    private Vector2 moveDirection;
    private int damage;
    private bool initialized = false;

    public void Init(Vector2 direction, int projectileDamage)
    {
        moveDirection = direction.normalized;
        damage = projectileDamage;
        initialized = true;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        if (!initialized) return;

        transform.position += (Vector3)(moveDirection * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & hitMask) == 0) return;

        Health playerHealth = other.GetComponent<Health>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}