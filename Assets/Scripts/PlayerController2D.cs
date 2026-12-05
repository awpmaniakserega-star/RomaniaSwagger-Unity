using UnityEngine;
using UnityEngine.InputSystem;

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
    public Transform visual; // Дочерний объект со спрайтом героя

    [Header("Спрайты (перетащи в Инспекторе)")]
    public SpriteRenderer spriteRenderer;
    public Sprite[] runFrames;
    public Sprite[] jumpFrames;
    public float runFps = 9f;

    private float jumpZ = 0f;
    private float vz = 0f;
    private bool onGround = true;
    private float animTimer = 0f;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float mx = 0f;
        float my = 0f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) mx -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) mx += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) my -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) my += 1f;

        Vector3 pos = transform.position;
        pos.x += mx * moveSpeedX * Time.deltaTime;
        pos.y = Mathf.Clamp(pos.y + my * moveSpeedY * Time.deltaTime, minCarpetY, maxCarpetY);
        transform.position = pos;

        if (mx != 0f && spriteRenderer != null)
            spriteRenderer.flipX = mx < 0f;

        if (onGround && kb.spaceKey.wasPressedThisFrame)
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

        UpdateAnimation(mx != 0f || my != 0f);
    }

    void UpdateAnimation(bool moving)
    {
        if (spriteRenderer == null) return;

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
