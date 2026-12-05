using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    private const string CoinsPrefKey = "RS_Coins";

    public static PlayerWallet Instance { get; private set; }

    [SerializeField] private int startingCoins = 0;

    public int Coins { get; private set; }
    public event Action<int> OnCoinsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Coins = PlayerPrefs.GetInt(CoinsPrefKey, startingCoins);
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        Coins += amount;
        SaveAndNotify();
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount < 0) return false;
        if (Coins < amount) return false;

        Coins -= amount;
        SaveAndNotify();
        return true;
    }

    public void ResetCoins()
    {
        Coins = startingCoins;
        SaveAndNotify();
    }

    private void SaveAndNotify()
    {
        PlayerPrefs.SetInt(CoinsPrefKey, Coins);
        PlayerPrefs.Save();
        OnCoinsChanged?.Invoke(Coins);
    }
}
