using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // ── Inspector ─────────────────────────────────────────────────
    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    [Header("Jump — Space Charge")]
    [Tooltip("Lực nhảy tối thiểu (charge = 0)")]
    [SerializeField] private float minJumpForce = 1f;

    [Tooltip("Lực nhảy tối đa (charge = 100%)")]
    [SerializeField] private float maxJumpForce = 10f;

    [Tooltip("Thời gian tụ lực tối đa (giây)")]
    [SerializeField] private float maxChargeTime = 3f;

    [Tooltip("Hiệu ứng particle khi đang charge (tuỳ chọn)")]
    [SerializeField] private ParticleSystem chargeParticles;

    [Header("Dash")]
    [Tooltip("Khoảng cách dash (Unity units)")]
    [SerializeField] private float dashDistance = 5f;

    [Tooltip("Tốc độ dash — càng cao dash càng nhanh")]
    [SerializeField] private float dashSpeed = 20f;

    [Tooltip("Thời gian hồi chiêu sau khi dash (giây)")]
    [SerializeField] private float dashCooldown = 1f;

    [Tooltip("Hiệu ứng particle khi dash (tuỳ chọn)")]
    [SerializeField] private ParticleSystem dashParticles;

    // ── Components ────────────────────────────────────────────────
    private Rigidbody2D body;
    private Health health;
    private Animator anim;
    private BoxCollider2D boxCollider;

    // ── State ─────────────────────────────────────────────────────
    private enum JumpState { Idle, Charging, Cooldown }
    private JumpState jumpState = JumpState.Idle;

    private float elapsedHoldTime = 0f;

    private float horizontalInput;

    private const float jumpCooldownTime = 0.3f;
    private float jumpCooldownTimer;

    // Dash state
    private bool isDashing = false;
    private float dashCooldownTimer = 0f;
    private float dashTimeLeft = 0f;
    private Vector2 dashDirection;

    // ─────────────────────────────────────────────────────────────

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
        health = GetComponent<Health>();
    }

    private void Update()
    {
        if (isDashing)
        {
            UpdateDash();
            return;
        }

        HandleMovement();
        HandleJumpInput();
        HandleDashInput();
        UpdateChargeParticles();

        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;
    }

    // ── Movement ──────────────────────────────────────────────────
    private void HandleMovement()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        if (horizontalInput > 0.01f)
            transform.localScale = Vector3.one;
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

        anim.SetBool("walk", horizontalInput != 0);
        anim.SetBool("grounded", isGrounded());

        body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);
        body.gravityScale = 0.5f;
    }

    // ── Jump ──────────────────────────────────────────────────────
    private void HandleJumpInput()
    {
        if (jumpState == JumpState.Cooldown)
        {
            jumpCooldownTimer -= Time.deltaTime;
            if (jumpCooldownTimer <= 0f)
                jumpState = JumpState.Idle;
            return;
        }

        if (jumpState == JumpState.Idle)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (!isGrounded()) return;
                jumpState = JumpState.Charging;
                elapsedHoldTime = 0f;
                Debug.Log(">>> BẮT ĐẦU TỤ LỰC NHẢY (Giữ Space)!");
            }
        }
        else if (jumpState == JumpState.Charging)
        {
            elapsedHoldTime += Time.deltaTime;

            if (elapsedHoldTime >= maxChargeTime)
            {
                elapsedHoldTime = maxChargeTime;
                ExecuteJump();
            }
            else if (Input.GetKeyUp(KeyCode.Space))
            {
                ExecuteJump();
            }
        }
    }

    private void ExecuteJump()
    {
        float chargeLevel = GetChargeLevel();
        ExecuteChargeJump(chargeLevel);
        jumpState = JumpState.Cooldown;
        jumpCooldownTimer = jumpCooldownTime;
    }

    private void ExecuteChargeJump(float chargeLevel)
    {
        float jumpForce = Mathf.Lerp(minJumpForce, maxJumpForce, chargeLevel);
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
        anim.SetTrigger("Jump");
        Debug.Log($"[Jump] charge={chargeLevel:P0}  force={jumpForce:F1}");
    }

    // ── Dash ──────────────────────────────────────────────────────
    private void HandleDashInput()
    {
        if (!(Input.GetKeyDown(KeyCode.LeftShift) || Input.GetMouseButtonDown(1)))
            return;
        if (dashCooldownTimer > 0f) return;
        if (jumpState == JumpState.Charging) return;

        StartDash();
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimeLeft = dashDistance / dashSpeed;

        float dir = horizontalInput != 0f
            ? Mathf.Sign(horizontalInput)
            : transform.localScale.x;
        dashDirection = new Vector2(dir, 0f);

        body.gravityScale = 0.5f;
        body.linearVelocity = dashDirection * dashSpeed;

        if (health != null)
            health.ActivateDashIFrames();

        anim.SetTrigger("Dash");

        if (dashParticles != null)
            dashParticles.Play();

        Debug.Log($"[Dash] dir={dir:+0;-0}  speed={dashSpeed}  distance={dashDistance}");
    }

    private void UpdateDash()
    {
        dashTimeLeft -= Time.deltaTime;
        
        // Liên tục set lại vận tốc để tránh bị ma sát hoặc các lực khác cản lại
        body.linearVelocity = dashDirection * dashSpeed;

        if (dashTimeLeft <= 0f)
            StopDash();
    }

    private void HandleDashCollision(Collision2D col)
    {
        if (!isDashing) return;

        // Có thể tường nằm ở wallLayer hoặc groundLayer
        if (((wallLayer.value | groundLayer.value) & (1 << col.gameObject.layer)) != 0)
        {
            // Kiểm tra xem góc chạm có phải là va chạm ở phía trước hướng dash không
            float dot = Vector2.Dot(col.contacts[0].normal, dashDirection);
            if (dot < -0.1f) // Bị cản ở phía trước
            {
                StopDash();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        HandleDashCollision(col);
    }

    private void OnCollisionStay2D(Collision2D col)
    {
        HandleDashCollision(col);
    }

    private void StopDash()
    {
        isDashing = false;
        dashCooldownTimer = dashCooldown;

        body.gravityScale = 0.5f;
        body.linearVelocity = isGrounded()
            ? Vector2.zero
            : new Vector2(0f, body.linearVelocity.y);

        if (dashParticles != null)
            dashParticles.Stop();

        Debug.Log($"[Dash] Kết thúc — cooldown {dashCooldown}s");
    }

    // ── Charge Particles ──────────────────────────────────────────
    private void UpdateChargeParticles()
    {
        if (chargeParticles == null) return;

        if (jumpState == JumpState.Charging)
        {
            if (!chargeParticles.isPlaying) chargeParticles.Play();
            var main = chargeParticles.main;
            main.simulationSpeed = 0.5f + GetChargeLevel() * 2.5f;
        }
        else
        {
            if (chargeParticles.isPlaying) chargeParticles.Stop();
        }
    }

    // ── Helpers ───────────────────────────────────────────────────
    private bool isGrounded()
    {
        if (body == null) return false;
        // Only return true when velocity.y is close to 0 or negative (not jumping up)
        if (body.linearVelocity.y > 0.1f) return false;

        float boxWidth = boxCollider.bounds.size.x * 0.8f; // Narrow width to 80% to avoid side-wall collisions
        float boxHeight = 0.1f;
        Vector2 boxSize = new Vector2(boxWidth, boxHeight);
        Vector2 boxCenter = new Vector2(boxCollider.bounds.center.x, boxCollider.bounds.min.y - boxHeight / 2f);

        Collider2D hit = Physics2D.OverlapBox(boxCenter, boxSize, 0f, groundLayer);
        return hit != null;
    }

    public bool IsGrounded => isGrounded();

    public bool canAttack() => jumpState != JumpState.Charging && !isDashing;

    // ── Public getters ────────────────────────────────────────────
    public float GetChargeLevel()
    {
        if (jumpState != JumpState.Charging) return 0f;
        return maxChargeTime > 0f ? Mathf.Clamp01(elapsedHoldTime / maxChargeTime) : 0f;
    }
    public bool IsCharging() => jumpState == JumpState.Charging;
    public bool IsDashing() => isDashing;
    public float GetDashCooldownRemaining() => Mathf.Max(0f, dashCooldownTimer);
}