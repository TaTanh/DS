using UnityEngine;

public class BossSpellObject : MonoBehaviour
{
    private int damage;
    public float hitRadius = 1.0f;
    public LayerMask hitMask;

    // Called by WeaponBoss when spawned
    public void Init(int spellDamage)
    {
        damage = spellDamage;
    }

    // TODO: Add this method to an Animation Event on the hit/damage frame
    public void DealSpellDamage()
    {
        Collider2D spellCollider = GetComponent<Collider2D>();

        if (spellCollider != null)
        {
            // Cách 1: Quét dựa trên chính BoxCollider2D đã gắn trong object này
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(hitMask);
            filter.useLayerMask = true;
            // Cho phép quét được mục tiêu ngay cả khi mục tiêu (Player) đứng yên từ trước
            // hoặc khi Player đang dùng IsTrigger
            filter.useTriggers = true;

            Collider2D[] hits = new Collider2D[10];
            int count = Physics2D.OverlapCollider(spellCollider, filter, hits);

            for (int i = 0; i < count; i++)
            {
                Health playerHealth = hits[i].GetComponent<Health>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
            }
        }
        else
        {
            // Cách 2: Phòng hờ trường hợp quên chưa gắn BoxCollider2D thì vẫn dùng hitRadius
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, hitRadius, hitMask);
            foreach (Collider2D hit in hits)
            {
                Health playerHealth = hit.GetComponent<Health>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }
            }
        }
    }

    // TODO: Add this method to an Animation Event at the very end of the animation
    public void DestroySpell()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}
