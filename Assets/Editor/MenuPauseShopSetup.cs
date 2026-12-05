using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class MenuPauseShopSetup
{
    private const string CanvasName = "MenuPauseShopCanvas";

    [MenuItem("RomaniaSwagger/Setup Menu, Pause & Shop")]
    public static void Setup()
    {
        EnsureSpritesImported();
        EnsureEventSystem();

        GameObject oldCanvas = GameObject.Find(CanvasName);
        if (oldCanvas != null)
            Object.DestroyImmediate(oldCanvas);

        Font font = GetDefaultFont();

        // Root Canvas
        GameObject canvasGo = new GameObject(CanvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        PlayerWallet wallet = canvasGo.AddComponent<PlayerWallet>();
        GameFlowManager flow = canvasGo.AddComponent<GameFlowManager>();

        // Shop music AudioSource
        AudioSource musicSource = canvasGo.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        AudioClip shopClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/shop_music.mp3");
        if (shopClip != null)
            musicSource.clip = shopClip;

        // 1. Gameplay Top Bar (Pause button + Coins counter)
        GameObject topBar = CreatePanel(canvasGo.transform, "GameplayTopBar", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
        // Coin badge (top-right, left of pause button)
        GameObject coinBadge = CreateBox(topBar.transform, "CoinBadge", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-230f, -60f), new Vector2(210f, 76f), new Color(0.08f, 0.08f, 0.12f, 0.78f));
        Sprite coinSprite = LoadSprite("Assets/Art/coin.png");
        if (coinSprite != null)
        {
            GameObject coinIconGo = CreateImageObj(coinBadge.transform, "CoinIcon", coinSprite, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(42f, 0f), new Vector2(56f, 56f));
            coinIconGo.GetComponent<Image>().preserveAspect = true;
        }
        else
        {
            CreateLabel(coinBadge.transform, "CoinGlyph", "C", font, 34, TextAnchor.MiddleCenter, new Color(1f, 0.84f, 0.15f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(38f, 0f), new Vector2(50f, 50f));
        }
        Text hudCoinsText = CreateLabel(coinBadge.transform, "HudCoinsText", "0", font, 36, TextAnchor.MiddleRight, new Color(1f, 0.88f, 0.3f), new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(-18f, 0f), new Vector2(-80f, 0f));

        Button pauseBtn = CreateButton(topBar.transform, "PauseButton", "||", font, 38, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-60f, -60f), new Vector2(84f, 76f), new Color(0.15f, 0.15f, 0.22f, 0.88f), Color.white);
        UnityEventTools.AddPersistentListener(pauseBtn.onClick, flow.PauseGame);

        // 2. Main Menu Panel
        GameObject mainMenu = CreatePanel(canvasGo.transform, "MainMenuPanel", Vector2.zero, Vector2.one, new Color(0.05f, 0.05f, 0.08f, 1f));
        Sprite menuBg = LoadSprite("Assets/Art/menu_bg.jpg");
        if (menuBg != null)
        {
            Image bgImg = mainMenu.GetComponent<Image>();
            bgImg.sprite = menuBg;
            bgImg.color = Color.white;
            bgImg.preserveAspect = false;
        }
        // Subtle dark gradient card on center
        GameObject menuCard = CreateBox(mainMenu.transform, "MenuCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680f, 720f), new Color(0.05f, 0.05f, 0.1f, 0.78f));
        CreateLabel(menuCard.transform, "Title", "РУМЫНСКИЙ СВАГЕР", font, 54, TextAnchor.MiddleCenter, new Color(1f, 0.84f, 0.2f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -85f), new Vector2(640f, 90f));

        Button playBtn = CreateButton(menuCard.transform, "PlayButton", "ИГРАТЬ", font, 40, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(460f, 92f), new Color(0.16f, 0.62f, 0.26f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(playBtn.onClick, flow.StartGame);

        Button menuShopBtn = CreateButton(menuCard.transform, "ShopButton", "МАГАЗИН", font, 38, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -5f), new Vector2(460f, 88f), new Color(0.76f, 0.52f, 0.12f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(menuShopBtn.onClick, flow.OpenShopFromMenu);

        Button quitBtn = CreateButton(menuCard.transform, "QuitButton", "ВЫХОД", font, 34, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -115f), new Vector2(460f, 80f), new Color(0.55f, 0.16f, 0.16f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(quitBtn.onClick, flow.QuitGame);

        // Volume row in Main Menu
        Button menuMuteBtn = CreateButton(menuCard.transform, "MenuMuteButton", "ЗВУК: ВКЛ", font, 26, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-140f, 95f), new Vector2(210f, 64f), new Color(0.2f, 0.22f, 0.3f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(menuMuteBtn.onClick, flow.ToggleMute);
        Text menuMuteLabel = menuMuteBtn.GetComponentInChildren<Text>();

        Slider menuSlider = CreateSlider(menuCard.transform, "MenuVolumeSlider", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(115f, 95f), new Vector2(260f, 40f));
        UnityEventTools.AddPersistentListener(menuSlider.onValueChanged, flow.SetVolume);

        // 3. Pause Panel
        GameObject pausePanel = CreatePanel(canvasGo.transform, "PausePanel", Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.65f));
        GameObject pauseCard = CreateBox(pausePanel.transform, "PauseCard", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620f, 680f), new Color(0.08f, 0.09f, 0.14f, 0.95f));
        CreateLabel(pauseCard.transform, "PauseTitle", "ПАУЗА", font, 52, TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -75f), new Vector2(540f, 80f));

        Button resumeBtn = CreateButton(pauseCard.transform, "ResumeButton", "ПРОДОЛЖИТЬ", font, 36, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(440f, 86f), new Color(0.16f, 0.62f, 0.26f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(resumeBtn.onClick, flow.ResumeGame);

        Button pauseShopBtn = CreateButton(pauseCard.transform, "PauseShopButton", "МАГАЗИН", font, 36, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(440f, 86f), new Color(0.76f, 0.52f, 0.12f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(pauseShopBtn.onClick, flow.OpenShopFromPause);

        Button toMenuBtn = CreateButton(pauseCard.transform, "ToMainMenuButton", "ГЛАВНОЕ МЕНЮ", font, 32, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -110f), new Vector2(440f, 80f), new Color(0.32f, 0.34f, 0.44f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(toMenuBtn.onClick, flow.ReturnToMainMenu);

        Button pauseMuteBtn = CreateButton(pauseCard.transform, "PauseMuteButton", "ЗВУК: ВКЛ", font, 26, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-135f, 90f), new Vector2(200f, 60f), new Color(0.2f, 0.22f, 0.3f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(pauseMuteBtn.onClick, flow.ToggleMute);
        Text pauseMuteLabel = pauseMuteBtn.GetComponentInChildren<Text>();

        Slider pauseSlider = CreateSlider(pauseCard.transform, "PauseVolumeSlider", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(110f, 90f), new Vector2(250f, 40f));
        UnityEventTools.AddPersistentListener(pauseSlider.onValueChanged, flow.SetVolume);

        // 4. Shop Panel
        GameObject shopPanel = CreatePanel(canvasGo.transform, "ShopPanel", Vector2.zero, Vector2.one, new Color(0.08f, 0.06f, 0.05f, 1f));
        Sprite shopBg = LoadSprite("Assets/Art/shop_bg.jpg");
        if (shopBg != null)
        {
            Image sImg = shopPanel.GetComponent<Image>();
            sImg.sprite = shopBg;
            sImg.color = Color.white;
        }

        // Animated Shopkeeper behind counter (left side)
        List<Sprite> keeperFrames = new List<Sprite>();
        for (int i = 0; i < 4; i++)
        {
            Sprite f = LoadSprite("Assets/Art/keeper/frame_" + i + ".png");
            if (f != null) keeperFrames.Add(f);
        }
        Sprite keeperInitial = keeperFrames.Count > 0 ? keeperFrames[0] : LoadSprite("Assets/Art/shop_keeper.png");
        GameObject keeperGo = CreateImageObj(shopPanel.transform, "ShopKeeper", keeperInitial, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(360f, 470f), new Vector2(460f, 520f));
        keeperGo.GetComponent<Image>().preserveAspect = true;
        if (keeperFrames.Count > 1)
        {
            UISpriteAnimator anim = keeperGo.AddComponent<UISpriteAnimator>();
            anim.SetFrames(keeperFrames.ToArray(), 5f);
        }

        // Shop counter table in front of keeper
        Sprite tableSprite = LoadSprite("Assets/Art/shop_table_clean.png") ?? LoadSprite("Assets/Art/shop_table.jpg");
        if (tableSprite != null)
        {
            GameObject tableGo = CreateImageObj(shopPanel.transform, "ShopTable", tableSprite, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(380f, 185f), new Vector2(720f, 340f));
            tableGo.GetComponent<Image>().preserveAspect = true;
        }

        // Top bar inside Shop
        GameObject shopHeader = CreateBox(shopPanel.transform, "ShopHeader", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -65f), new Vector2(1820f, 96f), new Color(0.06f, 0.06f, 0.1f, 0.82f));
        CreateLabel(shopHeader.transform, "ShopTitle", "ЛАВКА СВАГЕРА", font, 46, TextAnchor.MiddleLeft, new Color(1f, 0.84f, 0.2f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(260f, 0f), new Vector2(460f, 80f));
        Text shopCoinsText = CreateLabel(shopHeader.transform, "ShopCoinsText", "Монеты: 0", font, 38, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.35f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420f, 80f));

        Button debugCoinsBtn = CreateButton(shopHeader.transform, "DebugCoinsButton", "+100 (тест)", font, 26, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-320f, 0f), new Vector2(190f, 64f), new Color(0.26f, 0.42f, 0.62f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(debugCoinsBtn.onClick, flow.DebugAddCoins);

        Button shopBackBtn = CreateButton(shopHeader.transform, "ShopBackButton", "НАЗАД", font, 32, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-115f, 0f), new Vector2(190f, 68f), new Color(0.62f, 0.2f, 0.2f, 1f), Color.white);
        UnityEventTools.AddPersistentListener(shopBackBtn.onClick, flow.CloseShop);

        // Right-side goods panel
        GameObject goodsPanel = CreateBox(shopPanel.transform, "GoodsPanel", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-580f, -35f), new Vector2(1060f, 760f), new Color(0.06f, 0.06f, 0.1f, 0.82f));
        Text shopStatusText = CreateLabel(goodsPanel.transform, "ShopStatusText", "Выбирай товар, дорогой!", font, 32, TextAnchor.MiddleCenter, new Color(0.85f, 0.95f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -45f), new Vector2(980f, 64f));

        // 3 Item Cards
        Sprite med1 = LoadSprite("Assets/Art/medkitImgs_1.png");
        Sprite med2 = LoadSprite("Assets/Art/medkitImgs_2.png");
        Sprite med3 = LoadSprite("Assets/Art/medkitImgs_3.png");

        CreateShopCard(goodsPanel.transform, "Card_Medkit", med1, new Vector2(-335f, -25f), font, out Text medkitInfoText, out Button medkitBtn);
        UnityEventTools.AddPersistentListener(medkitBtn.onClick, flow.BuyMedkit);

        CreateShopCard(goodsPanel.transform, "Card_MaxHp", med2, new Vector2(0f, -25f), font, out Text maxHpInfoText, out Button maxHpBtn);
        UnityEventTools.AddPersistentListener(maxHpBtn.onClick, flow.BuyMaxHp);

        CreateShopCard(goodsPanel.transform, "Card_Vampirism", med3, new Vector2(335f, -25f), font, out Text vampirismInfoText, out Button vampirismBtn);
        UnityEventTools.AddPersistentListener(vampirismBtn.onClick, flow.BuyVampirism);

        // Wire SerializedFields on GameFlowManager
        SerializedObject so = new SerializedObject(flow);
        so.FindProperty("mainMenuPanel").objectReferenceValue = mainMenu;
        so.FindProperty("pausePanel").objectReferenceValue = pausePanel;
        so.FindProperty("shopPanel").objectReferenceValue = shopPanel;
        so.FindProperty("gameplayTopBar").objectReferenceValue = topBar;
        so.FindProperty("shopMusicSource").objectReferenceValue = musicSource;
        so.FindProperty("menuVolumeSlider").objectReferenceValue = menuSlider;
        so.FindProperty("pauseVolumeSlider").objectReferenceValue = pauseSlider;
        so.FindProperty("menuMuteLabel").objectReferenceValue = menuMuteLabel;
        so.FindProperty("pauseMuteLabel").objectReferenceValue = pauseMuteLabel;
        so.FindProperty("hudCoinsText").objectReferenceValue = hudCoinsText;
        so.FindProperty("shopCoinsText").objectReferenceValue = shopCoinsText;
        so.FindProperty("shopStatusText").objectReferenceValue = shopStatusText;
        so.FindProperty("medkitInfoText").objectReferenceValue = medkitInfoText;
        so.FindProperty("maxHpInfoText").objectReferenceValue = maxHpInfoText;
        so.FindProperty("vampirismInfoText").objectReferenceValue = vampirismInfoText;
        so.FindProperty("maxHpBuyButton").objectReferenceValue = maxHpBtn;
        so.FindProperty("vampirismBuyButton").objectReferenceValue = vampirismBtn;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Default visibility in editor (MainMenu active, others hidden)
        mainMenu.SetActive(true);
        pausePanel.SetActive(false);
        shopPanel.SetActive(false);
        topBar.SetActive(false);

        EditorUtility.SetDirty(canvasGo);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();

        Debug.Log("[MenuPauseShopSetup] Главное меню, Пауза и Магазин успешно настроены!");
    }

    private static void EnsureSpritesImported()
    {
        string[] paths =
        {
            "Assets/Art/menu_bg.jpg",
            "Assets/Art/shop_bg.jpg",
            "Assets/Art/shop_table_clean.png",
            "Assets/Art/shop_table.jpg",
            "Assets/Art/shop_keeper.png",
            "Assets/Art/keeper/frame_0.png",
            "Assets/Art/keeper/frame_1.png",
            "Assets/Art/keeper/frame_2.png",
            "Assets/Art/keeper/frame_3.png",
            "Assets/Art/medkitImgs_1.png",
            "Assets/Art/medkitImgs_2.png",
            "Assets/Art/medkitImgs_3.png",
            "Assets/Art/coin.png"
        };

        bool reimported = false;
        for (int i = 0; i < paths.Length; i++)
        {
            TextureImporter importer = AssetImporter.GetAtPath(paths[i]) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
                reimported = true;
            }
        }
        if (reimported) AssetDatabase.Refresh();
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;
        GameObject es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        es.AddComponent<StandaloneInputModule>();
#endif
    }

    private static Font GetDefaultFont()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return f;
    }

    private static Sprite LoadSprite(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = color.a > 0.01f;
        return go;
    }

    private static GameObject CreateBox(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static GameObject CreateImageObj(Transform parent, string name, Sprite sprite, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = sprite != null ? Color.white : new Color(1f, 1f, 1f, 0.15f);
        img.raycastTarget = false;
        return go;
    }

    private static Text CreateLabel(Transform parent, string name, string text, Font font, int fontSize, TextAnchor align, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        Text t = go.GetComponent<Text>();
        t.text = text;
        t.font = font;
        t.fontSize = fontSize;
        t.alignment = align;
        t.color = color;
        t.raycastTarget = false;
        return t;
    }

    private static Button CreateButton(Transform parent, string name, string label, Font font, int fontSize, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color bgColor, Color textColor)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.color = bgColor;

        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;

        Text t = CreateLabel(go.transform, "Text", label, font, fontSize, TextAnchor.MiddleCenter, textColor, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        t.fontStyle = FontStyle.Bold;
        return btn;
    }

    private static Slider CreateSlider(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        GameObject bg = CreatePanel(go.transform, "Background", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), new Color(0.22f, 0.24f, 0.3f, 1f));
        GameObject fillArea = CreatePanel(go.transform, "Fill Area", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), new Color(0, 0, 0, 0));
        GameObject fill = CreatePanel(fillArea.transform, "Fill", Vector2.zero, Vector2.one, new Color(0.95f, 0.72f, 0.16f, 1f));

        GameObject handleArea = CreatePanel(go.transform, "Handle Slide Area", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
        GameObject handle = CreateBox(handleArea.transform, "Handle", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(28f, 40f), Color.white);

        Slider slider = go.GetComponent<Slider>();
        slider.fillRect = fill.GetComponent<RectTransform>();
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.7f;
        return slider;
    }

    private static void CreateShopCard(Transform parent, string name, Sprite icon, Vector2 anchoredPos, Font font, out Text infoText, out Button buyBtn)
    {
        GameObject card = CreateBox(parent, name, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, new Vector2(310f, 580f), new Color(0.12f, 0.13f, 0.2f, 0.95f));
        GameObject iconGo = CreateImageObj(card.transform, "Icon", icon, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -135f), new Vector2(200f, 200f));
        iconGo.GetComponent<Image>().preserveAspect = true;

        infoText = CreateLabel(card.transform, "Info", "Товар", font, 28, TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -65f), new Vector2(280f, 180f));
        buyBtn = CreateButton(card.transform, "BuyButton", "КУПИТЬ", font, 30, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 65f), new Vector2(240f, 76f), new Color(0.18f, 0.65f, 0.28f, 1f), Color.white);
    }
}
