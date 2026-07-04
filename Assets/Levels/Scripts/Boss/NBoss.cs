using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NBoss : MonoBehaviour
{

	public Transform player;
	public bool isFlipped = false;

	[Header("AI Settings")]
	public float speed = 2.5f;

	// Biến này giờ chỉ dùng để bắt đầu AI (ví dụ: sau khi hết reappear)
	public bool isRunning = false; 

	private Rigidbody2D rb;
	private Animator animator;
	private WeaponBoss weaponBoss;

	void Start()
	{
		rb = GetComponent<Rigidbody2D>();
		animator = GetComponent<Animator>();
		weaponBoss = GetComponent<WeaponBoss>();

		if (player == null)
		{
			GameObject pObj = GameObject.FindGameObjectWithTag("Player");
			if (pObj != null)
			{
				player = pObj.transform;
			}
		}
	}

	void FixedUpdate()
	{
		if (!isRunning || player == null) return;

		// Kiểm tra xem Boss có đang chạy (hoặc chuẩn bị chuyển sang) các animation không được phép đi lại / đánh đè lên không
		AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
		AnimatorStateInfo nextInfo = animator.GetNextAnimatorStateInfo(0);

		bool CheckAction(AnimatorStateInfo info)
		{
			return info.IsName("Attack") || 
				   info.IsName("Attack-NoEffect") || 
				   info.IsName("SpellCast") ||
				   info.IsName("Spell") ||
				   info.IsName("Cast") ||
				   info.IsName("Hurt") || 
				   info.IsName("Hurt-NoEffect") ||
				   info.IsName("reappear") ||
				   info.IsName("Death");
		}

		bool isActioning = CheckAction(stateInfo) || CheckAction(nextInfo) || (weaponBoss != null && weaponBoss.isMultiCasting);

		// Ngừng mọi logic chạy/đánh nếu đang vướng animation ưu tiên
		if (isActioning)
		{
			animator.SetBool("isWalking", false);
			return;
		}

		// Tự đo khoảng cách để biết khi nào được đánh.
		float distanceToPlayer = Vector2.Distance(player.position, rb.position);

if (weaponBoss != null)
{
    LookAtPlayer();

    // Priority 1: Cast spell if player is in spell range and spell is ready.
    if (weaponBoss.TryCastSpell(player))
    {
        animator.SetBool("isWalking", false);
        return;
    }

    // Priority 2: If spell is on cooldown or player is too close, use attack 1.
    bool isEnraged = animator.GetBool("enraged");
    float triggerRange = isEnraged ? weaponBoss.enragedAttackTriggerRange : weaponBoss.attackTriggerRange;
    Vector3 triggerOffset = isEnraged ? weaponBoss.enragedAttackTriggerOffset : weaponBoss.attackTriggerOffset;
    Vector3 triggerCenter = transform.position;
    triggerCenter += transform.right * triggerOffset.x;
    triggerCenter += transform.up * triggerOffset.y;
    float triggerDistance = Vector2.Distance(player.position, triggerCenter);
    if (triggerDistance <= triggerRange)
    {
        animator.SetBool("isWalking", false);
        weaponBoss.TryAttack();
        return;
    }
}

// Priority 3: If neither attack can happen, chase player.
animator.SetBool("isWalking", true);
RunLogic();
	}

	public void RunLogic()
	{
		LookAtPlayer();

		Vector2 target = new Vector2(player.position.x, rb.position.y);
		Vector2 newPos = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
		rb.MovePosition(newPos);
	}

	// Chỉ cần 1 hàm này để cắm vào frame cuối của animation "reappear" (Xuất hiện)
	public void StartBossAI()
	{
		isRunning = true;
	}

	public void LookAtPlayer()
	{
		Vector3 flipped = transform.localScale;
		flipped.z *= -1f;

		if (transform.position.x > player.position.x && isFlipped)
		{
			transform.localScale = flipped;
			transform.Rotate(0f, 180f, 0f);
			isFlipped = false;
		}
		else if (transform.position.x < player.position.x && !isFlipped)
		{
			transform.localScale = flipped;
			transform.Rotate(0f, 180f, 0f);
			isFlipped = true;
		}
	}

}