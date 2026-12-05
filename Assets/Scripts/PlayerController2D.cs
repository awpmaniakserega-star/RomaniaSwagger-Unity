using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Движение по ковру")]
    public float moveSpeedX = 5f;
    public float moveSpeedY = 3f;
    public float minCarpetY = -3.8f;
    public float maxCarpetY = -1.2f;

    [Header("Прыжок")]
    public float jumpForce = 9.5f;
    public float gravity = 26f;
    public Transform visual;

    [Header("Спрайты")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] runFrames;
    public Sprite[] jumpFrames;
    public Sprite[] throwFrames;
    public Sprite[] tauntFrames;
    public float runFps = 9f;
    public float actionFps = 13f;

    [Header("Боёвка и насмешка")]
    public float attackCooldown = 0.35f;
    public float tauntCooldown = 5f;
    public float projectileSpeed = 12f;
    public int attackDamage = 5;
    public Sprite projectileSprite;

    public float TauntCooldownRemaining => Mathf.Max(0f, tauntCdTimer);
    public float TauntCooldownDuration => tauntCooldown;

    private float jumpZ = 0f;
    private float vz = 0f;
    private bool onGround = true;
    private float animTimer = 0f;

    private float attackCdTimer = 0f;
    private float tauntCdTimer = 0f;

    private bool isAttacking = false;
    private bool isTaunting = false;
    private float actionTimer = 0f;
    private bool projectileSpawned = false;

    void Update()
    {
        if (attackCdTimer > 0f) attackCdTimer -= Time.deltaTime;
        if (tauntCdTimer > 0f) tauntCdTimer -= Time.deltaTime;

        Vector2 move = GameInput.GetMove();

        Vector3 pos = transform.position;
        pos.x += move.x * moveSpeedX * Time.deltaTime;
        pos.y = Mathf.Clamp(pos.y + move.y * moveSpeedY * Time.deltaTime, minCarpetY, maxCarpetY);
        transform.position = pos;

        if (move.x != 0f && spriteRenderer != null)
            spriteRenderer.flipX = move.x < 0f;

        if (onGround && GameInput.GetJumpPressed())
        {
            vz = jumpForce;
            onGround = false;
        }

        if (!onGround)
        {
            vz -= gravity * Time.deltaTime;
            jumpZ += vz * Time.deltaTime;
            if (jumpZ <= 0f)
            {
                jumpZ = 0f;
                vz = 0f;
                onGround = true;
            }
        }

        if (visual != null)
            visual.localPosition = new Vector3(0f, jumpZ, 0f);

        if (GameInput.GetAttackPressed() && attackCdTimer <= 0f)
        {
            StartAttack();
        }
        else if (GameInput.GetTauntPressed() && tauntCdTimer <= 0f && !isAttacking)
        {
            StartTaunt();
        }

        UpdateAnimation(move.sqrMagnitude > 0.01f);
    }

    void StartAttack()
    {
        isAttacking = true;
        isTaunting = false;
        actionTimer = 0f;
        projectileSpawned = false;
        attackCdTimer = attackCooldown;
    }

    void StartTaunt()
    {
        isTaunting = true;
        isAttacking = false;
        actionTimer = 0f;
        tauntCdTimer = tauntCooldown;
    }

    void SpawnProjectile()
    {
        float dir = (spriteRenderer != null && spriteRenderer.flipX) ? -1f : 1f;
        Vector3 spawnPos = (visual != null ? visual.position : transform.position) + new Vector3(dir * 0.7f, 0.15f, 0f);
        var go = new GameObject("HeroProjectile");
        go.transform.position = spawnPos;
        var proj = go.AddComponent<PlayerProjectile>();
        proj.Init(dir, projectileSpeed, attackDamage, projectileSprite);
    }

    void UpdateAnimation(bool moving)
    {
        if (spriteRenderer == null) return;

        if (isAttacking)
        {
            if (throwFrames != null && throwFrames.Length > 0)
            {
                actionTimer += Time.deltaTime * actionFps;
                int idx = Mathf.FloorToInt(actionTimer);
                if (!projectileSpawned && idx >= Mathf.Min(2, throwFrames.Length - 1))
                {
                    SpawnProjectile();
                    projectileSpawned = true;
                }
                if (idx >= throwFrames.Length)
                {
                    if (!projectileSpawned) SpawnProjectile();
                    isAttacking = false;
                }
                else
                {
                    spriteRenderer.sprite = throwFrames[idx];
                    return;
                }
            }
            else
            {
                SpawnProjectile();
                isAttacking = false;
            }
        }

        if (isTaunting)
        {
            if (tauntFrames != null && tauntFrames.Length > 0)
            {
                actionTimer += Time.deltaTime * actionFps;
                int idx = Mathf.FloorToInt(actionTimer);
                if (idx >= tauntFrames.Length)
                {
                    isTaunting = false;
                }
                else
                {
                    spriteRenderer.sprite = tauntFrames[idx];
                    return;
                }
            }
            else
            {
                isTaunting = false;
            }
        }

        if (!onGround && jumpFrames != null && jumpFrames.Length > 0)
        {
            float t = Mathf.Clamp01((-vz + jumpForce) / (jumpForce * 2f));
            int idx = Mathf.Min(jumpFrames.Length - 1, Mathf.FloorToInt(t * jumpFrames.Length));
            spriteRenderer.sprite = jumpFrames[idx];
        }
        else if (runFrames != null && runFrames.Length > 0)
        {
            if (moving)
            {
                animTimer += Time.deltaTime * runFps;
                spriteRenderer.sprite = runFrames[Mathf.FloorToInt(animTimer) % runFrames.Length];
            }
            else
            {
                animTimer = 0f;
                spriteRenderer.sprite = runFrames[Mathf.Min(1, runFrames.Length - 1)];
            }
        }
    }
}
