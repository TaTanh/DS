using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHealth : MonoBehaviour
{
	public int health = 20;
	public GameObject deathEffect;
	public bool isInvulnerable = false;

	[Header("Exit Portal")]
	[SerializeField] private RuntimeAnimatorController portalAnimatorController;
	[SerializeField] private AudioClip portalSpawnSound;

	private BossUI bossUI;
	private int maxHealth;

	private void Start()
	{
		maxHealth = health;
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
		// Cập nhật Phase 2: ngưỡng 60% của máu tối đa
		if (health <= maxHealth * 0.6f && health > 0)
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
		isInvulnerable = true;

		// Stop Boss AI
		NBoss nBoss = GetComponent<NBoss>();
		if (nBoss != null)
		{
			nBoss.isRunning = false;
		}

		// Stop physics movement
		Rigidbody2D rb = GetComponent<Rigidbody2D>();
		if (rb != null)
		{
			rb.linearVelocity = Vector2.zero;
			rb.bodyType = RigidbodyType2D.Kinematic; // Make it kinematic so it stays in place
		}

		// Disable all colliders
		Collider2D[] colliders = GetComponentsInChildren<Collider2D>();
		foreach (var col in colliders)
		{
			col.enabled = false;
		}

		// Play Death animation
		Animator animator = GetComponent<Animator>();
		if (animator != null)
		{
			animator.SetBool("isDead", true);
		}

		if (bossUI != null)
		{
			bossUI.Hide();
		}

		StartCoroutine(PlayDeathAndDestroy());
	}

	private IEnumerator PlayDeathAndDestroy()
	{
		// Wait for the Death animation to complete (length is 1.0 second)
		yield return new WaitForSeconds(1.0f);

		if (deathEffect != null)
		{
			Instantiate(deathEffect, transform.position, Quaternion.identity);
		}

		// Play portal spawn sound
		if (portalSpawnSound != null && SoundManager.instance != null)
		{
			SoundManager.instance.PlaySound(portalSpawnSound);
		}

		// Spawn Exit Portal (DoorToLvlMainMenu)
		GameObject portal = new GameObject("DoorToLvlMainMenu");
		portal.transform.position = transform.position; // Spawn where the boss died
		portal.transform.localScale = new Vector3(8f, 8f, 1f);
		portal.transform.rotation = Quaternion.Euler(0f, 0f, -90f);
		portal.layer = 11; // Set to layer 11 (Triggers) to align with other level transition portals

		var sr = portal.AddComponent<SpriteRenderer>();
		sr.sortingLayerName = "Foreground";
		sr.sortingOrder = 5;

		var animator = portal.AddComponent<Animator>();
		if (portalAnimatorController != null)
		{
			animator.runtimeAnimatorController = portalAnimatorController;
			animator.Play("Spell-NoEffect");
		}

		var col = portal.AddComponent<BoxCollider2D>();
		col.isTrigger = true;
		col.size = new Vector2(0.5f, 0.5f);

		// Add Rigidbody2D Kinematic to guarantee physics triggers update properly
		var rb2d = portal.AddComponent<Rigidbody2D>();
		rb2d.bodyType = RigidbodyType2D.Kinematic;
		rb2d.simulated = true;

		// Add LevelExit pointing to VictoryScene
		var exit = portal.AddComponent<LevelExit>();
		var field = typeof(LevelExit).GetField("nextSceneName", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
		if (field != null)
		{
			field.SetValue(exit, "VictoryScene");
		}
		else
		{
			Debug.LogError("[BossHealth] nextSceneName field not found in LevelExit! Please ensure LevelExit has nextSceneName field.");
		}

		Destroy(gameObject);
	}
}