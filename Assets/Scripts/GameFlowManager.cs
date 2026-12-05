using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameFlowManager : MonoBehaviour
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        Shop
    }

    private const string VolumePrefKey = "RS_Volume";
    private const string MutePrefKey = "RS_Muted";

    public static GameFlowManager Instance { get; private set; }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject gameplayTopBar;

    [Header("Audio")]
    [SerializeField] private AudioSource shopMusicSource;
    [SerializeField] private Slider menuVolumeSlider;
    [SerializeField] private Slider pauseVolumeSlider;
    [SerializeField] private Text menuMuteLabel;
    [SerializeField] private Text pauseMuteLabel;

    [Header("Wallet UI")]
    [SerializeField] private Text hudCoinsText;
    [SerializeField] private Text shopCoinsText;
    [SerializeField] private Text shopStatusText;

    [Header("Shop Buttons & Labels")]
    [SerializeField] private Text medkitInfoText;
    [SerializeField] private Text maxHpInfoText;
    [SerializeField] private Text vampirismInfoText;
    [SerializeField] private Button maxHpBuyButton;
    [SerializeField] private Button vampirismBuyButton;

    [Header("Prices")]
    [SerializeField] private int medkitPrice = 30;
    [SerializeField] private int maxHpBasePrice = 50;
    [SerializeField] private int maxHpPriceStep = 25;
    [SerializeField] private int vampirismBasePrice = 80;
    [SerializeField] private int vampirismPriceStep = 40;

    private GameState _shopReturnState = GameState.MainMenu;
    private float _volume = 0.7f;
    private bool _muted = false;
    private bool _updatingSliders = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _volume = PlayerPrefs.GetFloat(VolumePrefKey, 0.7f);
        _muted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
    }

    private void Start()
    {
        if (PlayerWallet.Instance != null)
            PlayerWallet.Instance.OnCoinsChanged += HandleCoinsChanged;

        ShopUpgrades.SyncAllToPlayer();
        ApplyAudioSettings();
        RefreshAllUI();
        SetState(GameState.MainMenu);
    }

    private void OnDestroy()
    {
        if (PlayerWallet.Instance != null)
            PlayerWallet.Instance.OnCoinsChanged -= HandleCoinsChanged;
    }

    private void Update()
    {
        if (WasEscapePressed())
        {
            if (CurrentState == GameState.Playing)
                SetState(GameState.Paused);
            else if (CurrentState == GameState.Paused)
                SetState(GameState.Playing);
            else if (CurrentState == GameState.Shop)
                CloseShop();
        }
    }

    private bool WasEscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Escape))
            return true;
#endif
        return false;
    }

    public void StartGame()
    {
        SetState(GameState.Playing);
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.Playing)
            SetState(GameState.Paused);
    }

    public void ResumeGame()
    {
        SetState(GameState.Playing);
    }

    public void OpenShopFromMenu()
    {
        _shopReturnState = GameState.MainMenu;
        SetState(GameState.Shop);
    }

    public void OpenShopFromPause()
    {
        _shopReturnState = GameState.Paused;
        SetState(GameState.Shop);
    }

    public void CloseShop()
    {
        SetState(_shopReturnState);
    }

    public void ReturnToMainMenu()
    {
        SetState(GameState.MainMenu);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void SetVolume(float value)
    {
        if (_updatingSliders) return;
        _volume = Mathf.Clamp01(value);
        if (_volume > 0.001f && _muted)
            _muted = false;
        SaveAndApplyAudio();
    }

    public void ToggleMute()
    {
        _muted = !_muted;
        SaveAndApplyAudio();
    }

    public void BuyMedkit()
    {
        if (PlayerWallet.Instance == null) return;
        if (!PlayerWallet.Instance.TrySpendCoins(medkitPrice))
        {
            SetShopStatus("Не хватает монет!");
            return;
        }

        ShopUpgrades.UseMedkit();
        SetShopStatus("Аптечка куплена (+10 HP)!");
        RefreshAllUI();
    }

    public void BuyMaxHp()
    {
        if (PlayerWallet.Instance == null) return;
        if (ShopUpgrades.MaxHpLevel >= ShopUpgrades.MaxHpUpgradeCap)
        {
            SetShopStatus("Макс. HP уже на максимуме!");
            return;
        }

        int price = GetMaxHpPrice();
        if (!PlayerWallet.Instance.TrySpendCoins(price))
        {
            SetShopStatus("Не хватает монет!");
            return;
        }

        ShopUpgrades.UpgradeMaxHp();
        SetShopStatus("Макс. HP увеличено (+" + ShopUpgrades.HpPerUpgrade + ")!");
        RefreshAllUI();
    }

    public void BuyVampirism()
    {
        if (PlayerWallet.Instance == null) return;
        if (ShopUpgrades.VampirismLevel >= ShopUpgrades.VampirismUpgradeCap)
        {
            SetShopStatus("Вампиризм уже на максимуме!");
            return;
        }

        int price = GetVampirismPrice();
        if (!PlayerWallet.Instance.TrySpendCoins(price))
        {
            SetShopStatus("Не хватает монет!");
            return;
        }

        ShopUpgrades.UpgradeVampirism();
        SetShopStatus("Вампиризм улучшен до ур. " + ShopUpgrades.VampirismLevel + "!");
        RefreshAllUI();
    }

    public void DebugAddCoins()
    {
        if (PlayerWallet.Instance != null)
        {
            PlayerWallet.Instance.AddCoins(100);
            SetShopStatus("+100 тестовых монет!");
        }
    }

    private int GetMaxHpPrice() => maxHpBasePrice + ShopUpgrades.MaxHpLevel * maxHpPriceStep;
    private int GetVampirismPrice() => vampirismBasePrice + ShopUpgrades.VampirismLevel * vampirismPriceStep;

    private void SetState(GameState newState)
    {
        CurrentState = newState;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(newState == GameState.MainMenu);
        if (pausePanel != null) pausePanel.SetActive(newState == GameState.Paused);
        if (shopPanel != null) shopPanel.SetActive(newState == GameState.Shop);
        if (gameplayTopBar != null) gameplayTopBar.SetActive(newState == GameState.Playing);

        Time.timeScale = (newState == GameState.Playing) ? 1f : 0f;

        if (shopMusicSource != null)
        {
            if (newState == GameState.Shop)
            {
                if (!shopMusicSource.isPlaying)
                    shopMusicSource.Play();
            }
            else
            {
                if (shopMusicSource.isPlaying)
                    shopMusicSource.Stop();
            }
        }

        if (newState == GameState.Shop)
            SetShopStatus("Выбирай товар, дорогой!");

        RefreshAllUI();
    }

    private void HandleCoinsChanged(int newCoins)
    {
        RefreshAllUI();
    }

    private void RefreshAllUI()
    {
        int coins = PlayerWallet.Instance != null ? PlayerWallet.Instance.Coins : 0;
        if (hudCoinsText != null) hudCoinsText.text = coins.ToString();
        if (shopCoinsText != null) shopCoinsText.text = "Монеты: " + coins;

        if (medkitInfoText != null)
            medkitInfoText.text = "АПТЕЧКА\n+10 HP\nЦена: " + medkitPrice;

        if (maxHpInfoText != null)
        {
            if (ShopUpgrades.MaxHpLevel >= ShopUpgrades.MaxHpUpgradeCap)
                maxHpInfoText.text = "МАКС. HP\nУр. MAX\nКуплено";
            else
                maxHpInfoText.text = "МАКС. HP (+5)\nУр. " + ShopUpgrades.MaxHpLevel + "/" + ShopUpgrades.MaxHpUpgradeCap + "\nЦена: " + GetMaxHpPrice();
        }
        if (maxHpBuyButton != null)
            maxHpBuyButton.interactable = ShopUpgrades.MaxHpLevel < ShopUpgrades.MaxHpUpgradeCap;

        if (vampirismInfoText != null)
        {
            if (ShopUpgrades.VampirismLevel >= ShopUpgrades.VampirismUpgradeCap)
                vampirismInfoText.text = "ВАМПИРИЗМ\nУр. MAX\nКуплено";
            else
                vampirismInfoText.text = "ВАМПИРИЗМ\nУр. " + ShopUpgrades.VampirismLevel + "/" + ShopUpgrades.VampirismUpgradeCap + "\nЦена: " + GetVampirismPrice();
        }
        if (vampirismBuyButton != null)
            vampirismBuyButton.interactable = ShopUpgrades.VampirismLevel < ShopUpgrades.VampirismUpgradeCap;
    }

    private void SetShopStatus(string message)
    {
        if (shopStatusText != null)
            shopStatusText.text = message;
    }

    private void SaveAndApplyAudio()
    {
        PlayerPrefs.SetFloat(VolumePrefKey, _volume);
        PlayerPrefs.SetInt(MutePrefKey, _muted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyAudioSettings();
    }

    private void ApplyAudioSettings()
    {
        AudioListener.volume = _muted ? 0f : _volume;
        if (shopMusicSource != null)
            shopMusicSource.volume = _muted ? 0f : _volume;

        _updatingSliders = true;
        if (menuVolumeSlider != null) menuVolumeSlider.value = _volume;
        if (pauseVolumeSlider != null) pauseVolumeSlider.value = _volume;
        _updatingSliders = false;

        string label = _muted ? "ЗВУК: ВЫКЛ" : "ЗВУК: ВКЛ";
        if (menuMuteLabel != null) menuMuteLabel.text = label;
        if (pauseMuteLabel != null) pauseMuteLabel.text = label;
    }
}
