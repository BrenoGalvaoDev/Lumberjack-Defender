using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerResources : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] int wood;
    [SerializeField] int coin;

    public UnityAction<int> onWoodChange;
    public UnityAction<int> onCoinChange;

    public int Wood { get => wood; set => wood = value; }
    public int Coin { get => coin; set => coin = value; }

    private void Start()
    {
        LoadInfo();
        onWoodChange.Invoke(wood);
        onCoinChange.Invoke(coin);
    }

    public void SpendCoins(int value)
    {
        coin -= value;
        SaveInfo();
    }

    public void SpendWood(int value)
    {
        wood -= value;
        SaveInfo();
    }

    public void ManagerWood(int i)
    {
        Wood += i;
        SaveInfo();
        onWoodChange?.Invoke(Wood);
    }

    public void ManagerCoin(int i)
    {
        Coin += i;
        SaveInfo();
        onCoinChange?.Invoke(Coin);
    }

    void SaveInfo()
    {
        PlayerPrefs.SetInt("Coin", coin);
        PlayerPrefs.SetInt("Wood", wood);
    }
    void LoadInfo()
    {
        coin = PlayerPrefs.GetInt("Coin", 100);
        wood = PlayerPrefs.GetInt("Wood", 100);
    }
}
