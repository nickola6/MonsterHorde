using System;
using UnityEngine;

public class CoinWallet : MonoBehaviour
{
    private const string PrefsKey = "Coins";

    [SerializeField] private int _startCoins = 25;

    public event Action<int> CoinsChanged;

    public int Coins { get; private set; }

    private void Awake()
    {
        Coins = PlayerPrefs.GetInt(PrefsKey, _startCoins);
    }

    public void Add(int amount)
    {
        SetCoins(Coins + amount);
    }

    public bool TrySpend(int amount)
    {
        if (Coins < amount)
            return false;

        SetCoins(Coins - amount);
        return true;
    }

    private void SetCoins(int value)
    {
        Coins = value;
        PlayerPrefs.SetInt(PrefsKey, Coins);
        PlayerPrefs.Save();

        CoinsChanged?.Invoke(Coins);
    }
}
