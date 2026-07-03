using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private int damage = 1; // Sát thương đạn
    private float direction;
    private bool hit;

    private Animator anim;
    private BoxCollider2D boxCollider;
    private float lifetime;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (hit) return;

        float movementSpeed = speed * Time.deltaTime * direction;
        transform.Translate(movementSpeed, 0, 0);
        lifetime += Time.deltaTime;
        if (lifetime > 5)    {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hit) return; // Tránh gây sát thương nhiều lần (penetration) nếu không cần thiết
        
        hit = true;
        boxCollider.enabled = false;
        anim.SetTrigger("explode");

        // Gây sát thương nếu trúng quái
        if (collision.CompareTag("Enemy"))
        {
            Health enemyHealth = collision.GetComponent<Health>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(damage);
        }
        
        // Gây sát thương nếu trúng Boss
        BossHealth bossHealth = collision.GetComponent<BossHealth>();
        if (bossHealth != null)
        {
            bossHealth.TakeDamage(Mathf.RoundToInt(damage));
        }
    }

    public void SetDirection(float _direction)
    {   
        lifetime = 0;
        direction = _direction;
        gameObject.SetActive(true);
        hit = false;
        boxCollider.enabled = true;
        float localScaleX = transform.localScale.x;
        if (Mathf.Sign(localScaleX) != direction)
            localScaleX = -localScaleX;
        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);
    }
    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}