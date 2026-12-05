using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class CombatHudSetup
{
    private static Sprite circleSprite;

    [MenuItem("Tools/RomaniaSwagger/Setup Combat & HUD")]
    public static void BuildCombatHud()
    {
        if (Object.FindAnyObjectByType<GameInput>() == null)
            new GameObject("GameSystems").AddComponent<GameInput>();

        var es = Object.FindAnyObjectByType<EventSystem>();
        if (es == null) es = new GameObject("EventSystem").AddComponent<EventSystem>();
        var oldModule = es.GetComponent<StandaloneInputModule>();
        if (oldModule != null) Object.DestroyImmediate(oldModule);
        if (es.GetComponent<InputSystemUIInputModule>() == null)
            es.gameObject.AddComponent<InputSystemUIInputModule>();

        var player = Object.FindAnyObjectByType<PlayerController2D>();
        PlayerStats stats = null;
        if (player != null)
        {
            stats = player.GetComponent<PlayerStats>() ?? player.gameObject.AddComponent<PlayerStats>();
            player.throwFrames = LoadFrameSequence("Assets/Art/hero3d/frames", "throw_");
            player.tauntFrames = LoadFrameSequence("Assets/Art/hero3d/frames", "taunt_");
            EditorUtility.SetDirty(player);
        }

        var oldCanvas = GameObject.Find("GameHUD_Canvas");
        if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);

        var canvasGo = new GameObject("GameHUD_Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        var hud = canvasGo.AddComponent<GameHUD>();
        hud.stats = stats;
        hud.player = player;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var topLeft = CreateRect("TopLeftPanel", canvasGo.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(36, -32), new Vector2(440, 150));
        var (hpFill, hpText) = CreateBar(topLeft, "HPBar", new Vector2(0, 0), new Vector2(420, 40), new Color(0.85f, 0.18f, 0.22f, 1f), font, "HP: 20 / 20");
        var (expFill, expText) = CreateBar(topLeft, "EXPBar", new Vector2(0, -52), new Vector2(420, 32), new Color(0.18f, 0.65f, 0.95f, 1f), font, "LVL 1   EXP: 0 / 100");
        var tauntInfo = CreateRect("TauntInfo", topLeft, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(4, -96), new Vector2(420, 34));

        hud.hpFill = hpFill;
        hud.hpText = hpText;
        hud.expFill = expFill;
        hud.expText = expText;
        hud.pcTauntText = AddText(tauntInfo, font, "Насмешка [T]: Готово", 24, TextAnchor.MiddleLeft, new Color(1f, 0.92f, 0.55f, 1f));

        var modeRect = CreateRect("ModeToggleButton", canvasGo.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-36, -32), new Vector2(320, 62));
        modeRect.gameObject.AddComponent<Image>().color = new Color(0.12f, 0.14f, 0.2f, 0.85f);
        hud.modeToggleButton = modeRect.gameObject.AddComponent<Button>();
        hud.modeToggleText = AddText(CreateRect("Label", modeRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero), font, "Управление: ПК", 24, TextAnchor.MiddleCenter, Color.white);

        var mobileRoot = CreateRect("MobileControls", canvasGo.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        hud.mobileControlsRoot = mobileRoot.gameObject;

        var joyBg = CreateRect("JoystickBG", mobileRoot, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(70, 60), new Vector2(240, 240));
        var joyBgImg = joyBg.gameObject.AddComponent<Image>();
        joyBgImg.sprite = GetCircleSprite();
        joyBgImg.color = new Color(1f, 1f, 1f, 0.22f);

        var joyKnob = CreateRect("JoystickHandle", joyBg, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100));
        var joyKnobImg = joyKnob.gameObject.AddComponent<Image>();
        joyKnobImg.sprite = GetCircleSprite();
        joyKnobImg.color = new Color(1f, 1f, 1f, 0.65f);

        var joystick = joyBg.gameObject.AddComponent<VirtualJoystick>();
        joystick.background = joyBg;
        joystick.handle = joyKnob;
        joystick.maxRadius = 85f;

        CreateTouchBtn(mobileRoot, "BtnAttack", new Vector2(-80, 90), 170, new Color(0.92f, 0.32f, 0.18f, 0.8f), "АТАКА", TouchActionButton.ActionType.Attack, font);
        CreateTouchBtn(mobileRoot, "BtnJump", new Vector2(-280, 60), 150, new Color(0.22f, 0.78f, 0.38f, 0.8f), "ПРЫЖОК", TouchActionButton.ActionType.Jump, font);

        var (tauntBtnRect, tauntTxt) = CreateTouchBtn(mobileRoot, "BtnTaunt", new Vector2(-120, 290), 135, new Color(0.62f, 0.28f, 0.88f, 0.8f), "ТАУНТ", TouchActionButton.ActionType.Taunt, font);
        var cdRect = CreateRect("CooldownOverlay", tauntBtnRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        var cdImg = cdRect.gameObject.AddComponent<Image>();
        cdImg.sprite = GetCircleSprite();
        cdImg.color = new Color(0f, 0f, 0f, 0.65f);
        cdImg.type = Image.Type.Filled;
        cdImg.fillMethod = Image.FillMethod.Radial360;
        cdImg.fillAmount = 0f;
        cdImg.raycastTarget = false;
        hud.mobileTauntCooldownFill = cdImg;
        hud.mobileTauntLabel = tauntTxt;

        Debug.Log($"Combat & HUD готовы! Throw: {(player?.throwFrames?.Length ?? 0)}, Taunt: {(player?.tauntFrames?.Length ?? 0)}");
    }

    static Sprite[] LoadFrameSequence(string dir, string prefix)
    {
        if (!Directory.Exists(dir)) return new Sprite[0];
        return Directory.GetFiles(dir, prefix + "*.png")
            .OrderBy(f => {
                var m = Regex.Match(Path.GetFileNameWithoutExtension(f), @"\d+");
                return m.Success ? int.Parse(m.Value) : 0;
            })
            .Select(f => AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace('\\', '/')))
            .Where(s => s != null)
            .ToArray();
    }

    static RectTransform CreateRect(string name, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    static (Image, Text) CreateBar(Transform parent, string name, Vector2 pos, Vector2 size, Color fillColor, Font font, string text)
    {
        var bg = CreateRect(name, parent, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), pos, size);
        bg.gameObject.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.12f, 0.82f);

        var fillRect = CreateRect("Fill", bg, Vector2.zero, Vector2.one, new Vector2(0, 0.5f), Vector2.zero, new Vector2(-6, -6));
        var fillImg = fillRect.gameObject.AddComponent<Image>();
        fillImg.color = fillColor;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 1f;

        var txt = AddText(CreateRect("Text", bg, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero), font, text, 22, TextAnchor.MiddleCenter, Color.white);
        return (fillImg, txt);
    }

    static (RectTransform, Text) CreateTouchBtn(Transform parent, string name, Vector2 pos, float size, Color color, string label, TouchActionButton.ActionType type, Font font)
    {
        var rt = CreateRect(name, parent, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), pos, new Vector2(size, size));
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = GetCircleSprite();
        img.color = color;
        rt.gameObject.AddComponent<TouchActionButton>().actionType = type;

        var txt = AddText(CreateRect("Label", rt, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero), font, label, 24, TextAnchor.MiddleCenter, Color.white);
        txt.raycastTarget = false;
        return (rt, txt);
    }

    static Text AddText(RectTransform rt, Font font, string text, int size, TextAnchor align, Color color)
    {
        var t = rt.gameObject.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.fontStyle = FontStyle.Bold;
        var outline = rt.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0, 0, 0, 0.85f);
        outline.effectDistance = new Vector2(2, -2);
        return t;
    }

    static Sprite GetCircleSprite()
    {
        if (circleSprite != null) return circleSprite;
        const int s = 128;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        float r = s * 0.5f;
        for (int y = 0; y < s; y++)
        {
            for (int x = 0; x < s; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((r - d) * 0.5f)));
            }
        }
        tex.Apply();
        circleSprite = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
        return circleSprite;
    }
}
