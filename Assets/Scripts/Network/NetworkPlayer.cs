using PurrNet;
using PurrNet.Cheetah;
using UnityEngine;

public partial class NetworkPlayer : SimulatedIdentity
{
    [Header("Movement")]
    public float speed = 7f;
    public float acceleration = 60f;
    public float deceleration = 70f;
    public float airControl = 0.6f;

    [Header("Jump")]
    public float jumpForce = 12f;
    public float gravityMultiplier = 2f;
    public float maxFallSpeed = 10f;
    public float coyoteTime = 0.15f;
    public float jumpBufferTime = 0.1f;

    [Header("Hand")]
    public Transform hand;
    public SpriteRenderer handSprite;
    public float handSpeed = 7f;
    public float handMaxDistance = 1f;

    [Header("Dash")]
    public float dashSpeed = 18f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    [Header("Shoot")]
    public NetworkBullet projectilePrefab;
    public Transform shootPoint;
    public float bulletSpeed = 15f;
    public float reloadTime = 0.5f;

    [Header("Hit & Stun")]
    public float hitDistance = 0.5f;
    public float pistolHitForce = 3f;
    public float punchHitForce = 5f;
    public float stunDuration = 0.6f;
    public float stunRotationSpeed = 720f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public LayerMask groundLayer;

    [Header("Visuals & Refs")]
    public SpriteRenderer spriteRender;
    public TrailRenderer dashTrail;
    public GameObject blastPrefab;
    public SpriteRenderer crownSprite;
    public Animator animator;
    public Animator handAnimator;
    public int maxScreenHeight = 1000;

    // Simulated state
    public int playerSlot = 1;
    public PlayerID ownerPlayer;
    public int colorIndex;
    public int baseHealth = 3;
    public int health = 3;
    public int wins;
    public bool isDead;
    public bool canMove = true;
    public bool canJump = true;
    public bool canMoveHand = true;
    public bool isDashing;
    public bool stunned;
    public bool isInvulnerable;
    public bool isReloading;
    public bool isJumping;
    public bool wasGrounded;
    public bool hasCrown;
    public bool allowColorChange = true;
    public bool matchIsLoading;

    public float coyoteCounter;
    public float jumpBufferCounter;
    public float dashTimer;
    public float dashCooldownTimer;
    public float reloadTimer;
    public float shootAnimTimer;
    public float stunTimer;
    public float stunBlinkTimer;
    public bool stunBlinkWhite;

    public Vector2 moveInput;
    public Vector2 aimDirection = Vector2.right;
    public bool jumpHeld;
    public bool jumpPressed;
    public bool shootHeld;
    public bool dashPressed;
    public int colorStep;

    public NetworkPlayer lastHitBy;

    private PurrRigidbody2D rb;
    private Collider2D col;

    [Local] private int lastDisplayedHealth = int.MinValue;
    [Local] private int lastDisplayedColor = int.MinValue;

    [Simulate]
    void EnsureComponents()
    {
        if (rb == null) rb = GetComponent<PurrRigidbody2D>();
        if (col == null) col = GetComponent<Collider2D>();
    }

    [Simulate, With<Owner>]
    void ReadInput()
    {
        float mx = Input.GetAxisRaw("Horizontal");
        float my = Input.GetAxisRaw("Vertical");
        moveInput = new Vector2(mx, my);

        bool jNow = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        jumpPressed = jNow && !jumpHeld;
        jumpHeld = jNow;

        shootHeld = Input.GetMouseButton(0) || Input.GetKey(KeyCode.J);
        dashPressed = Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.K);

        colorStep = 0;
        if (Input.GetKeyDown(KeyCode.E)) colorStep = 1;
        else if (Input.GetKeyDown(KeyCode.Q)) colorStep = -1;

        if (canMoveHand && !isDead)
        {
            Ray aimRay = Camera.main.ScreenPointToRay(Input.mousePosition);
            float worldX = aimRay.origin.x;
            float worldY = aimRay.origin.y;
            if (Mathf.Abs(aimRay.direction.z) > 0.0001f)
            {
                float t = (transform.position.z - aimRay.origin.z) / aimRay.direction.z;
                worldX = aimRay.origin.x + aimRay.direction.x * t;
                worldY = aimRay.origin.y + aimRay.direction.y * t;
            }
            Vector2 toMouse = new Vector2(worldX - transform.position.x, worldY - transform.position.y);
            if (toMouse.sqrMagnitude > 0.001f)
                aimDirection = toMouse.normalized;
            else if (moveInput.sqrMagnitude > 0.01f)
                aimDirection = moveInput.normalized;
        }
    }

    [Simulate]
    void TickState()
    {
        float dt = Match.deltaTime;

        if (dashCooldownTimer > 0f) dashCooldownTimer -= dt;
        if (shootAnimTimer > 0f) shootAnimTimer -= dt;

        if (colorStep != 0 && allowColorChange && !isDead)
        {
            colorIndex += colorStep;
            colorStep = 0;
        }

        if (isDead) return;

        // Jump timers
        bool grounded = IsGrounded();
        coyoteCounter = grounded ? coyoteTime : coyoteCounter - dt;
        if (jumpPressed)
        {
            jumpBufferCounter = jumpBufferTime;
            jumpPressed = false;
        }
        else
        {
            jumpBufferCounter -= dt;
        }

        // Reload timer
        if (isReloading)
        {
            reloadTimer -= dt;
            if (reloadTimer <= 0f)
            {
                isReloading = false;
                reloadTimer = 0f;
            }
        }

        // Stun timer
        if (stunned)
        {
            stunTimer -= dt;
            stunBlinkTimer += dt;
            if (stunBlinkTimer >= 0.1f)
            {
                stunBlinkTimer = 0f;
                stunBlinkWhite = !stunBlinkWhite;
            }

            if (stunTimer <= 0f)
            {
                if (health > 0)
                {
                    stunned = false;
                    isInvulnerable = false;
                    canJump = true;
                    canMoveHand = true;
                    if (rb != null) rb.linearVelocity = Vector2.zero;
                }
            }
        }

        // Dash timer & punch detection
        if (isDashing)
        {
            dashTimer -= dt;
            Punch();
            if (dashTimer <= 0f)
            {
                isDashing = false;
                canMoveHand = true;
                if (rb != null) rb.linearVelocity = Vector2.zero;
            }
        }

        // Movement & actions
        if (canMove && !isDashing && !stunned && canJump && rb != null)
        {
            float targetSpeed = moveInput.x * speed;
            float speedDiff = targetSpeed - rb.linearVelocity.x;
            float accelRate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;
            if (!grounded) accelRate *= airControl;
            rb.AddForce(Vector2.right * speedDiff * accelRate);

            if (jumpBufferCounter > 0f && coyoteCounter > 0f && !isJumping)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                isJumping = true;
                jumpBufferCounter = 0f;
            }

            rb.gravityScale = (!grounded && rb.linearVelocity.y < maxFallSpeed) ? gravityMultiplier : 1f;

            if (!wasGrounded && grounded)
            {
                ResetDash();
                View(() => { if (animator != null) animator.SetTrigger("Land"); });
            }

            wasGrounded = grounded;
            if (grounded) isJumping = false;
        }

        // Dash trigger
        if (dashPressed)
        {
            dashPressed = false;
            TryDash();
        }

        // Shoot trigger
        if (shootHeld && canMove && !isDashing && !isReloading && !stunned)
        {
            FireShot();
        }

        // Hand position update
        if (canMove && canMoveHand && hand != null)
        {
            Vector2 dir = aimDirection.sqrMagnitude > 0.0001f ? aimDirection.normalized : Vector2.right;
            hand.position = transform.position + (Vector3)(dir * handMaxDistance);
            hand.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        }

        // Health & Bounds
        if (health <= 0)
        {
            TriggerDeath();
        }
        else if (!matchIsLoading)
        {
            CheckWorldBounds();
        }

        View(() => SyncVisuals(grounded));
    }

    bool IsGrounded()
    {
        if (groundCheck == null) return false;
        RaycastHit2D hit = Physics2D.Raycast(groundCheck.position, Vector2.down, 0.1f, groundLayer);
        return hit.collider != null;
    }

    void TryDash()
    {
        if (!canMove || isDashing || stunned || isDead || dashCooldownTimer > 0f) return;

        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;
        canMoveHand = false;

        Vector2 dir = aimDirection.sqrMagnitude > 0.0001f ? aimDirection.normalized : Vector2.right;
        if (rb != null) rb.linearVelocity = dir * dashSpeed;

        View(() =>
        {
            if (animator != null)
            {
                animator.SetBool("Jump", false);
                animator.SetBool("Dash", true);
            }
            if (handAnimator != null) handAnimator.SetBool("Reload", false);
            if (dashTrail != null) dashTrail.emitting = true;
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Dash);
        });
    }

    void Punch()
    {
        if (hand == null) return;
        Collider2D[] hits = Physics2D.OverlapCircleAll(hand.position, hitDistance);
        foreach (var hit in hits)
        {
            if (hit == null) continue;
            var target = hit.GetComponent<NetworkPlayer>();
            if (target != null && target != this && !target.isDead)
            {
                target.TakeHit(10, transform.position, false, this);
            }
        }
    }

    void FireShot()
    {
        if (projectilePrefab == null || shootPoint == null) return;

        isReloading = true;
        reloadTimer = reloadTime;
        shootAnimTimer = 0.2f;

        Vector2 dir = aimDirection.sqrMagnitude > 0.0001f ? aimDirection.normalized : Vector2.right;
        Quaternion rot = hand != null ? hand.rotation : Quaternion.identity;

        var bullet = Instantiate(projectilePrefab, shootPoint.position, rot);
        bullet.shooter = this;
        bullet.direction = dir;
        bullet.speed = bulletSpeed;
        bullet.colorIndex = colorIndex;

        View(() =>
        {
            if (animator != null) animator.SetBool("Shoot", true);
            if (handAnimator != null)
            {
                handAnimator.speed = reloadTime > 0.01f ? 1f / reloadTime : 1f;
                handAnimator.SetTrigger("Shoot");
                handAnimator.SetBool("Reload", true);
            }
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Shoot);
        });
    }

    public void TakeHit(int force, Vector3 sourcePos, bool pistol, NetworkPlayer attacker)
    {
        if (isDead || isInvulnerable) return;

        Vector2 dir = ((Vector2)(transform.position - sourcePos)).normalized;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;
        Vector2 knockback = new Vector2(dir.x, Mathf.Abs(dir.y) * 0.5f).normalized;

        if (rb != null)
            rb.AddForce(knockback * (pistol ? pistolHitForce : punchHitForce) * force, ForceMode2D.Impulse);

        if (attacker != null) lastHitBy = attacker;

        health--;
        stunned = true;
        isInvulnerable = true;
        canJump = false;
        canMoveHand = false;
        stunTimer = stunDuration;
        stunBlinkTimer = 0f;
        stunBlinkWhite = true;

        View(() =>
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Hit);
            if (CameraManager.Instance != null) CameraManager.Instance.ShakeCamera(0.5f, 0.5f);
            if (animator != null) animator.SetBool("Hit", true);
        });
    }

    public void KillPlayer() => health = 0;

    public void ResetDash() => dashCooldownTimer = 0f;

    public void SetMovementState(bool enabled)
    {
        canMove = enabled;
        if (rb != null)
        {
            if (!enabled) rb.linearVelocity = Vector2.zero;
            rb.constraints = enabled ? RigidbodyConstraints2D.FreezeRotation : RigidbodyConstraints2D.FreezeAll;
        }
    }

    public void Respawn(Vector3 position)
    {
        health = baseHealth;
        isDead = false;
        canJump = true;
        canMoveHand = true;
        stunned = false;
        isDashing = false;
        isInvulnerable = false;
        isReloading = false;
        reloadTimer = 0f;
        dashTimer = 0f;
        stunTimer = 0f;
        lastHitBy = null;

        transform.position = position;
        transform.rotation = Quaternion.identity;

        if (rb != null)
        {
            rb.simulated = true;
            rb.position = position;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
        if (col != null) col.enabled = true;

        int cIdx = colorIndex;
        View(() => RespawnView(cIdx));
    }

    void TriggerDeath()
    {
        if (isDead) return;
        isDead = true;
        health = 0;
        canJump = false;
        canMoveHand = false;
        hasCrown = false;
        transform.rotation = Quaternion.identity;

        if (rb != null) rb.simulated = false;
        if (col != null) col.enabled = false;

        Vector3 deathPos = transform.position;
        int deathColorIndex = colorIndex;

        View(() => PlayDeathView(deathPos, deathColorIndex));
    }

    void CheckWorldBounds()
    {
        if (Mathf.Abs(transform.position.x) > 16f || transform.position.y < -10f || transform.position.y > 16f)
            KillPlayer();
    }

    Color GetCurrentColor(int idx)
    {
        if (SkinManager.Instance == null || SkinManager.Instance.AvailableColors.Count == 0) return Color.white;
        int count = SkinManager.Instance.AvailableColors.Count;
        int safeIdx = ((idx % count) + count) % count;
        return SkinManager.Instance.AvailableColors[safeIdx].Color;
    }

    void RespawnView(int cIdx)
    {
        if (dashTrail != null) dashTrail.emitting = false;
        if (spriteRender != null)
        {
            spriteRender.enabled = true;
            spriteRender.color = GetCurrentColor(cIdx);
            spriteRender.transform.localRotation = Quaternion.identity;
        }
        if (handSprite != null) handSprite.enabled = true;
        if (animator != null)
        {
            animator.SetBool("Hit", false);
            animator.SetBool("Dash", false);
            animator.SetBool("Shoot", false);
        }
        if (handAnimator != null)
        {
            handAnimator.SetBool("Reload", false);
            handAnimator.speed = 1f;
        }
    }

    void PlayDeathView(Vector3 deathPos, int deathColorIndex)
    {
        Color c = GetCurrentColor(deathColorIndex);
        if (blastPrefab != null)
        {
            GameObject blast = Instantiate(blastPrefab, deathPos, Quaternion.identity);
            var blastComp = blast.GetComponent<Blast>();
            if (blastComp != null) blastComp.SetRedColor(c);
        }
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Death);
        if (dashTrail != null) dashTrail.emitting = false;
        if (spriteRender != null) spriteRender.enabled = false;
        if (handSprite != null) handSprite.enabled = false;
        if (crownSprite != null) crownSprite.enabled = false;
    }

    [On<Events.Spawned>, Local]
    void InitVisuals()
    {
        if (spriteRender == null) spriteRender = GetComponentInChildren<SpriteRenderer>();

        if (dashTrail != null) dashTrail.emitting = false;
        name = $"NetPlayer {playerSlot}";

        Color c = GetCurrentColor(colorIndex);
        if (spriteRender != null)
        {
            spriteRender.color = c;
            spriteRender.sortingOrder = playerSlot;
        }
        if (handSprite != null) handSprite.sortingOrder = playerSlot;

        if (SkinManager.Instance != null) SkinManager.Instance.AssignColor(playerSlot, colorIndex);
        if (HUDManager.Instance != null) HUDManager.Instance.DisplayPlayerCards(playerSlot);
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(SFXType.Join);
    }

    void SyncVisuals(bool grounded)
    {
        Color normalColor = GetCurrentColor(colorIndex);

        if (spriteRender != null)
        {
            spriteRender.flipX = aimDirection.x < 0f;
            if (stunned)
            {
                spriteRender.transform.Rotate(0, 0, stunRotationSpeed * Time.deltaTime);
                spriteRender.color = stunBlinkWhite ? Color.white : Color.red;
            }
            else
            {
                spriteRender.transform.localRotation = Quaternion.identity;
                spriteRender.color = normalColor;
            }
        }

        if (handSprite != null)
        {
            handSprite.enabled = !isDead && !stunned;
            handSprite.flipY = aimDirection.x < 0f;
            if (aimDirection.x > 0f) handSprite.flipX = false;
        }

        if (crownSprite != null) crownSprite.enabled = !isDead && hasCrown;
        if (dashTrail != null) dashTrail.emitting = isDashing;

        if (animator != null)
        {
            float velMag = rb != null ? rb.linearVelocity.magnitude : 0f;
            animator.SetFloat("Speed", velMag);
            animator.SetBool("Dash", isDashing);
            animator.SetBool("Hit", stunned);
            animator.SetBool("Shoot", shootAnimTimer > 0f);
            animator.SetBool("Jump", !isDashing && !isReloading && !grounded);
        }

        if (handAnimator != null)
        {
            handAnimator.SetBool("Reload", isReloading);
            if (!isReloading) handAnimator.speed = 1f;
        }

        if (HUDManager.Instance != null)
        {
            if (lastDisplayedHealth != health)
            {
                lastDisplayedHealth = health;
                HUDManager.Instance.UpdatePlayerHealth(playerSlot, health);
            }
            if (lastDisplayedColor != colorIndex)
            {
                lastDisplayedColor = colorIndex;
                HUDManager.Instance.UpdateColorPlayerCard(playerSlot, normalColor);
            }
        }
    }
}
