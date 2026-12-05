using UnityEngine;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    public PlayerStats stats;
    public PlayerController2D player;

    [Header("Полосы HP / EXP")]
    public Image hpFill;
    public Text hpText;
    public Image expFill;
    public Text expText;

    [Header("Насмешка")]
    public Text pcTauntText;
    public Image mobileTauntCooldownFill;
    public Text mobileTauntLabel;

    [Header("Переключатель ПК / Мобилка")]
    public GameObject mobileControlsRoot;
    public Button modeToggleButton;
    public Text modeToggleText;

    void Start()
    {
        if (stats == null) stats = FindAnyObjectByType<PlayerStats>();
        if (player == null) player = FindAnyObjectByType<PlayerController2D>();

        if (stats != null) stats.OnStatsChanged += RefreshStats;
        if (modeToggleButton != null) modeToggleButton.onClick.AddListener(ToggleControlMode);

        RefreshStats();
        RefreshModeUI();
    }

    void OnDestroy()
    {
        if (stats != null) stats.OnStatsChanged -= RefreshStats;
    }

    public void ToggleControlMode()
    {
        GameInput.IsMobileMode = !GameInput.IsMobileMode;
        RefreshModeUI();
    }

    void RefreshModeUI()
    {
        if (mobileControlsRoot != null)
            mobileControlsRoot.SetActive(GameInput.IsMobileMode);
        if (modeToggleText != null)
            modeToggleText.text = GameInput.IsMobileMode ? "Управление: Мобилка" : "Управление: ПК";
    }

    void RefreshStats()
    {
        if (stats == null) return;
        if (hpFill != null) hpFill.fillAmount = stats.maxHp > 0 ? (float)stats.currentHp / stats.maxHp : 0f;
        if (hpText != null) hpText.text = $"HP: {stats.currentHp} / {stats.maxHp}";
        if (expFill != null) expFill.fillAmount = stats.expToNext > 0 ? (float)stats.exp / stats.expToNext : 0f;
        if (expText != null) expText.text = $"LVL {stats.level}   EXP: {stats.exp} / {stats.expToNext}";
    }

    void Update()
    {
        if (player == null) return;
        float rem = player.TauntCooldownRemaining;
        float dur = Mathf.Max(0.01f, player.TauntCooldownDuration);

        if (pcTauntText != null)
            pcTauntText.text = rem > 0f ? $"Насмешка [T]: {rem:0.0}с" : "Насмешка [T]: Готово";

        if (mobileTauntCooldownFill != null)
            mobileTauntCooldownFill.fillAmount = rem / dur;

        if (mobileTauntLabel != null)
            mobileTauntLabel.text = rem > 0f ? $"{rem:0.0}с" : "ТАУНТ";
    }
}
