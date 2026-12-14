using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public const int SlotCount = 8;

    [SerializeField] private InventorySlot[] slots = new InventorySlot[SlotCount];

    public event Action Changed;
    public event Action<int> SelectionChanged;

    public int SelectedIndex { get; private set; }
    public InventorySlot SelectedSlot => slots[SelectedIndex];

    public InventorySlot GetSlot(int index)
    {
        return slots[index];
    }

    public int CountOf(ItemData item)
    {
        int count = 0;
        foreach (InventorySlot slot in slots)
        {
            if (slot.item == item) count += slot.count;
        }
        return count;
    }

    private void Update()
    {
        for (int i = 0; i < SlotCount; i++)
        {
            if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame)
            {
                Select(i);
            }
        }
    }

    public void Select(int index)
    {
        SelectedIndex = index;
        SelectionChanged?.Invoke(index);
    }

    public bool Add(ItemData item, int amount)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.item == item && slot.count < item.MaxStack)
            {
                slot.count += amount;
                Changed?.Invoke();
                return true;
            }
        }

        foreach (InventorySlot slot in slots)
        {
            if (slot.IsEmpty)
            {
                slot.item = item;
                slot.count = amount;
                Changed?.Invoke();
                return true;
            }
        }

        return false;
    }

    public void RemoveFromSelected(int amount)
    {
        RemoveAt(SelectedIndex, amount);
    }

    public void RemoveAt(int index, int amount)
    {
        InventorySlot slot = slots[index];
        slot.count -= amount;

        if (slot.count <= 0)
        {
            slot.item = null;
            slot.count = 0;
        }

        Changed?.Invoke();
    }

    public void Swap(int from, int to)
    {
        if (from == to)
        {
            return;
        }

        InventorySlot source = slots[from];
        InventorySlot target = slots[to];

        if (!source.IsEmpty && source.item == target.item)
        {
            target.count += source.count;
            source.item = null;
            source.count = 0;
        }
        else
        {
            (slots[from], slots[to]) = (slots[to], slots[from]);
        }

        Changed?.Invoke();
    }
}