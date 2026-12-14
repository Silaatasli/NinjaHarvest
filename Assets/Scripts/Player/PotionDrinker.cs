using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Health), typeof(Inventory))]
public class PotionDrinker : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private Health health;
    private Inventory inventory;

    public event Action Drank;
    public event Action Refused;

    private void Awake()
    {
        health = GetComponent<Health>();
        inventory = GetComponent<Inventory>();
    }

    private void Update()
    {
        if (!Keyboard.current.qKey.wasPressedThisFrame) return;
        if (!gameManager.IsPlaying || Time.timeScale == 0f || health.IsDead) return;

        int index = FindPotion();
        if (index < 0 || health.Current >= health.Max)
        {
            Refused?.Invoke();
            return;
        }

        PotionItem potion = (PotionItem)inventory.GetSlot(index).item;
        health.Heal(potion.HealAmountFor(health));
        inventory.RemoveAt(index, 1);
        Drank?.Invoke();
    }

    private int FindPotion()
    {
        int fullHealIndex = -1;

        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            InventorySlot slot = inventory.GetSlot(i);
            if (slot.IsEmpty || slot.item is not PotionItem potion) continue;

            if (!potion.FullHeal) return i;
            if (fullHealIndex < 0) fullHealIndex = i;
        }

        return fullHealIndex;
    }
}