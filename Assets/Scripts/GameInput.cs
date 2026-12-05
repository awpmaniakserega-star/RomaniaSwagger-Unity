using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static bool IsMobileMode { get; set; }
    public static Vector2 TouchMove { get; set; }

    private static bool jumpQueued;
    private static bool attackQueued;
    private static bool tauntQueued;

    void Awake()
    {
        IsMobileMode = Application.isMobilePlatform;
    }

    public static void TriggerJump() => jumpQueued = true;
    public static void TriggerAttack() => attackQueued = true;
    public static void TriggerTaunt() => tauntQueued = true;

    public static Vector2 GetMove()
    {
        float mx = TouchMove.x;
        float my = TouchMove.y;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) mx -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) mx += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) my -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) my += 1f;
        }

        return new Vector2(Mathf.Clamp(mx, -1f, 1f), Mathf.Clamp(my, -1f, 1f));
    }

    public static bool GetJumpPressed()
    {
        var kb = Keyboard.current;
        return jumpQueued || (kb != null && kb.spaceKey.wasPressedThisFrame);
    }

    public static bool GetAttackPressed()
    {
        if (attackQueued) return true;

        var kb = Keyboard.current;
        if (kb != null && (kb.jKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame))
            return true;

        if (!IsMobileMode)
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (!overUI) return true;
            }
        }
        return false;
    }

    public static bool GetTauntPressed()
    {
        var kb = Keyboard.current;
        return tauntQueued || (kb != null && (kb.tKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame));
    }

    void LateUpdate()
    {
        jumpQueued = false;
        attackQueued = false;
        tauntQueued = false;
    }
}
