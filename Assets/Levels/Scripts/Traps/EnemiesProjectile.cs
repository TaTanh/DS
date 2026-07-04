using UnityEngine;
using System.Collections;

public class EnemyProjectile : EnemyDamage
{
    [SerializeField] private float speed;
    [SerializeField] private float resetTime;
    private float lifetime;

    private Animator anim;
    private Collider2D coll;
    private SpriteRenderer spriteRend;
    private Coroutine deactivateCoroutine;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    public void ActivateProjectile()
    {
        if (deactivateCoroutine != null)
        {
            StopCoroutine(deactivateCoroutine);
            deactivateCoroutine = null;
        }

        lifetime = 0;
        if (coll != null) coll.enabled = true;
        if (spriteRend != null) spriteRend.enabled = true;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        float movementSpeed = speed * Time.deltaTime;
        transform.Translate(movementSpeed, 0, 0);

        lifetime += Time.deltaTime;
        if (lifetime > resetTime)
            Deactivate();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") || collision.gameObject.layer == LayerMask.NameToLayer("Enemy") || collision.gameObject.name.Contains("MoonPebbleGolem") || collision.gameObject.name.Contains("Golem"))
        {
            return; // Ignore enemy collisions completely
        }
        base.OnTriggerEnter2D(collision); //Execute logic from parent script first
        Deactivate(); //When this hits any object deactivate arrow
    }

    private void Deactivate()
    {
        if (coll != null) coll.enabled = false;

        if (deactivateCoroutine != null)
        {
            StopCoroutine(deactivateCoroutine);
            deactivateCoroutine = null;
        }

        if (anim != null)
        {
            bool hasExplode = false;
            foreach (var param in anim.parameters)
            {
                if (param.name == "explode")
                {
                    hasExplode = true;
                    break;
                }
            }

            if (hasExplode)
            {
                anim.SetTrigger("explode");
                deactivateCoroutine = StartCoroutine(DeactivateAfterDelay(0.5f));
                return;
            }
        }

        if (spriteRend != null) spriteRend.enabled = false;
        gameObject.SetActive(false);
    }

    private IEnumerator DeactivateAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        deactivateCoroutine = null;
        if (spriteRend != null) spriteRend.enabled = false;
        gameObject.SetActive(false);
    }

    protected void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            collision.GetComponent<Health>().TakeDamage(damage);
    }
}