using System;
using System.Reflection;
using UnityEngine;

public static class ShopUpgrades
{
    private const string MaxHpLevelKey = "RS_Upgrade_MaxHpLevel";
    private const string VampirismLevelKey = "RS_Upgrade_VampirismLevel";

    public const int MaxHpUpgradeCap = 5;
    public const int VampirismUpgradeCap = 5;
    public const int HpPerUpgrade = 5;
    public const int MedkitHealAmount = 10;

    public static int MaxHpLevel
    {
        get => PlayerPrefs.GetInt(MaxHpLevelKey, 0);
        private set
        {
            PlayerPrefs.SetInt(MaxHpLevelKey, Mathf.Clamp(value, 0, MaxHpUpgradeCap));
            PlayerPrefs.Save();
        }
    }

    public static int VampirismLevel
    {
        get => PlayerPrefs.GetInt(VampirismLevelKey, 0);
        private set
        {
            PlayerPrefs.SetInt(VampirismLevelKey, Mathf.Clamp(value, 0, VampirismUpgradeCap));
            PlayerPrefs.Save();
        }
    }

    public static int BonusMaxHp => MaxHpLevel * HpPerUpgrade;

    public static bool UpgradeMaxHp()
    {
        if (MaxHpLevel >= MaxHpUpgradeCap) return false;
        MaxHpLevel++;
        ApplyMaxHpBonusToPlayer(HpPerUpgrade);
        return true;
    }

    public static bool UpgradeVampirism()
    {
        if (VampirismLevel >= VampirismUpgradeCap) return false;
        VampirismLevel++;
        return true;
    }

    public static void UseMedkit()
    {
        HealPlayer(MedkitHealAmount);
    }

    public static void SyncAllToPlayer()
    {
        if (BonusMaxHp <= 0) return;
        Component stats = FindPlayerStats();
        if (stats == null) return;

        // Try setting max HP if base is 20 and hasn't been boosted yet
        Type t = stats.GetType();
        BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        FieldInfo maxHpField = FindField(t, flags, "maxHp", "maxHP", "maxHealth", "MaxHp", "MaxHP");
        FieldInfo curHpField = FindField(t, flags, "currentHp", "currentHP", "currentHealth", "hp", "HP");

        if (maxHpField != null && maxHpField.FieldType == typeof(int))
        {
            int curMax = (int)maxHpField.GetValue(stats);
            int targetMax = 20 + BonusMaxHp;
            if (curMax < targetMax)
            {
                int diff = targetMax - curMax;
                maxHpField.SetValue(stats, targetMax);
                if (curHpField != null && curHpField.FieldType == typeof(int))
                {
                    int cur = (int)curHpField.GetValue(stats);
                    curHpField.SetValue(stats, cur + diff);
                }
            }
        }
    }

    private static void ApplyMaxHpBonusToPlayer(int delta)
    {
        Component stats = FindPlayerStats();
        if (stats == null) return;

        Type t = stats.GetType();
        BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        MethodInfo addMaxMethod = t.GetMethod("AddMaxHp", flags)
            ?? t.GetMethod("AddMaxHP", flags)
            ?? t.GetMethod("IncreaseMaxHp", flags);

        if (addMaxMethod != null && addMaxMethod.GetParameters().Length == 1)
        {
            addMaxMethod.Invoke(stats, new object[] { delta });
            return;
        }

        FieldInfo maxHpField = FindField(t, flags, "maxHp", "maxHP", "maxHealth", "MaxHp", "MaxHP");
        FieldInfo curHpField = FindField(t, flags, "currentHp", "currentHP", "currentHealth", "hp", "HP");

        if (maxHpField != null && maxHpField.FieldType == typeof(int))
        {
            int curMax = (int)maxHpField.GetValue(stats);
            maxHpField.SetValue(stats, curMax + delta);
        }
        if (curHpField != null && curHpField.FieldType == typeof(int))
        {
            int cur = (int)curHpField.GetValue(stats);
            curHpField.SetValue(stats, cur + delta);
        }
    }

    private static void HealPlayer(int amount)
    {
        Component stats = FindPlayerStats();
        if (stats == null) return;

        Type t = stats.GetType();
        BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        MethodInfo healMethod = t.GetMethod("Heal", flags) ?? t.GetMethod("AddHp", flags);
        if (healMethod != null && healMethod.GetParameters().Length == 1)
        {
            healMethod.Invoke(stats, new object[] { amount });
            return;
        }

        FieldInfo maxHpField = FindField(t, flags, "maxHp", "maxHP", "maxHealth", "MaxHp", "MaxHP");
        FieldInfo curHpField = FindField(t, flags, "currentHp", "currentHP", "currentHealth", "hp", "HP");

        if (curHpField != null && curHpField.FieldType == typeof(int))
        {
            int cur = (int)curHpField.GetValue(stats);
            int max = (maxHpField != null && maxHpField.FieldType == typeof(int))
                ? (int)maxHpField.GetValue(stats)
                : 20 + BonusMaxHp;
            curHpField.SetValue(stats, Mathf.Min(max, cur + amount));
        }
    }

    private static Component FindPlayerStats()
    {
        MonoBehaviour[] all = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != null && all[i].GetType().Name == "PlayerStats")
                return all[i];
        }
        return null;
    }

    private static FieldInfo FindField(Type t, BindingFlags flags, params string[] names)
    {
        for (int i = 0; i < names.Length; i++)
        {
            FieldInfo f = t.GetField(names[i], flags);
            if (f != null) return f;
        }
        return null;
    }
}
