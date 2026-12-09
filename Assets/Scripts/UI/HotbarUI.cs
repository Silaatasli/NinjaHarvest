using System;
using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private HotbarSlotUI[] slots;

    private void OnEnable()
    {
        inventory.Changed += Refresh;
        inventory.SelectionChanged += HandleSelectionChanged;

        foreach (HotbarSlotUI slot in slots)
        {
            slot.Clicked += HandleSlotClicked;
        }
    }

    private void OnDisable()
    {
        inventory.Changed -= Refresh;
        inventory.SelectionChanged -= HandleSelectionChanged;

        foreach (HotbarSlotUI slot in slots)
        {
            slot.Clicked -= HandleSlotClicked;
        }
    }

    private void Start()
    {
        Refresh();
        HandleSelectionChanged(inventory.SelectedIndex);
    }

    private void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].Show(inventory.GetSlot(i));
        }
    }

    private void HandleSelectionChanged(int index)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].SetSelected(i == index);
        }
    }

    private void HandleSlotClicked(HotbarSlotUI slot)
    {
        int index = Array.IndexOf(slots, slot);
        inventory.Select(index);
    }
}