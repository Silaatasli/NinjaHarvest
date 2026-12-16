using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    [SerializeField] private int startingGold = 20;

    public int Gold { get; private set; }
    public int TotalEarned { get; private set; }

    public event Action<int> Changed;

    private void Awake()
    {
        Gold = startingGold;
    }

    private void Start()
    {
        Changed?.Invoke(Gold);
    }

    public void Add(int amount)
    {
        Gold += amount;
        TotalEarned += amount;
        Changed?.Invoke(Gold);
    }

    public bool TrySpend(int amount)
    {
        if (amount > Gold) return false;
        Gold -= amount;
        Changed?.Invoke(Gold);
        return true;
    }
}