using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform FirePoint;
    [SerializeField] private GameObject[] bulletPrefab;
    [SerializeField] private AudioClip bulletSound;
    private Animator anim;
    private PlayerMovement playerMovement;
    private float cooldownTimer = Mathf.Infinity;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Input.GetMouseButton(0) && cooldownTimer > attackCooldown && playerMovement.canAttack())
            Attack();

        cooldownTimer += Time.deltaTime;
    }

    private void Attack()
    {
        SoundManager.instance.PlaySound(bulletSound);
        anim.SetTrigger("attack");
        cooldownTimer = 0;
        int bulletIndex = findBullets();
        bulletPrefab[bulletIndex].transform.position = FirePoint.position;
        bulletPrefab[bulletIndex].GetComponent<Projectile>().SetDirection(Mathf.Sign(transform.localScale.x));
    }
    private int findBullets()
    {
        for (int i = 0; i < bulletPrefab.Length; i++)
        {
            if (!bulletPrefab[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
}