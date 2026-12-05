using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour, IDamageable
{
    public int maxHp = 20;
    public int currentHp = 20;
    public int level = 1;
    public int exp = 0;
    public int expToNext = 100;

    public event Action OnStatsChanged;

    void Awake()
    {
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || currentHp <= 0) return;
        currentHp = Mathf.Max(0, currentHp - amount);
        OnStatsChanged?.Invoke();
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        currentHp = Mathf.Min(maxHp, currentHp + amount);
        OnStatsChanged?.Invoke();
    }

    public void AddExp(int amount)
    {
        if (amount <= 0) return;
        exp += amount;
        while (exp >= expToNext)
        {
            exp -= expToNext;
            level++;
            maxHp += 5;
            currentHp = maxHp;
            expToNext = Mathf.RoundToInt(expToNext * 1.4f);
        }
        OnStatsChanged?.Invoke();
    }
}
