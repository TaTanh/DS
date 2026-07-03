using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
	public int health = 20;
	public GameObject deathEffect;
	public bool isInvulnerable = false;

	private BossUI bossUI;

	private void Start()
	{
		bossUI = FindFirstObjectByType<BossUI>();
		if (bossUI != null)
		{
			bossUI.Initialize(health, "Moon Herald");
		}
	}

	public void TakeDamage(int damage)
	{
		if (isInvulnerable)
			return;

		health -= damage;
		if (bossUI != null)
		{
			bossUI.SetHP(health);
		}

		CheckHealth();
	}

	// Hàm mới dành riêng cho sát thương môi trường (đá rơi trúng, v.v.)
	public void TakeEnvironmentDamage(int damage)
	{
		if (isInvulnerable)
			return;

		health -= damage;
		if (bossUI != null)
		{
			bossUI.SetHP(health);
		}
		
		// Kích hoạt animation khựng lại (Hurt)
		GetComponent<Animator>().SetTrigger("hurtTrigger");
		
		CheckHealth();
	}

	private void CheckHealth()
	{
		// Cập nhật Phase 2
		if (health <= 10 && health > 0)
		{
			Animator animator = GetComponent<Animator>();
			if (animator != null && !animator.GetBool("enraged"))
			{
				animator.SetBool("enraged", true);
				if (bossUI != null)
				{
					bossUI.FlashPhaseTransition();
				}
			}
		}

		if (health <= 0)
		{
			Die();
		}
	}

	void Die()
	{
		if (bossUI != null)
		{
			bossUI.Hide();
		}
		if (deathEffect != null)
		{
			Instantiate(deathEffect, transform.position, Quaternion.identity);
		}
		Destroy(gameObject);
	}
}