using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotbarUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private HotbarSlotUI[] slots;
    [SerializeField] private Image dragIcon;

    private int dragFrom = -1;

    private void OnEnable()
    {
        inventory.Changed += Refresh;
        inventory.SelectionChanged += HandleSelectionChanged;

        foreach (HotbarSlotUI slot in slots)
        {
            slot.Clicked += HandleSlotClicked;
            slot.DragStarted += HandleDragStarted;
            slot.Dragging += HandleDragging;
            slot.DragEnded += HandleDragEnded;
            slot.DroppedOn += HandleDroppedOn;
        }
    }

    private void OnDisable()
    {
        inventory.Changed -= Refresh;
        inventory.SelectionChanged -= HandleSelectionChanged;

        foreach (HotbarSlotUI slot in slots)
        {
            slot.Clicked -= HandleSlotClicked;
            slot.DragStarted -= HandleDragStarted;
            slot.Dragging -= HandleDragging;
            slot.DragEnded -= HandleDragEnded;
            slot.DroppedOn -= HandleDroppedOn;
        }
    }

    private void Start()
    {
        dragIcon.gameObject.SetActive(false);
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

    private void HandleDragStarted(HotbarSlotUI slot)
    {
        int index = Array.IndexOf(slots, slot);
        InventorySlot data = inventory.GetSlot(index);

        if (data.IsEmpty)
        {
            return;
        }

        dragFrom = index;
        dragIcon.sprite = data.item.Icon;
        dragIcon.gameObject.SetActive(true);
        slot.SetDimmed(true);
    }

    private void HandleDragging(PointerEventData eventData)
    {
        if (dragFrom < 0)
        {
            return;
        }

        dragIcon.transform.position = eventData.position;
    }

    private void HandleDroppedOn(HotbarSlotUI target)
    {
        if (dragFrom < 0)
        {
            return;
        }

        inventory.Swap(dragFrom, Array.IndexOf(slots, target));
    }

    private void HandleDragEnded()
    {
        if (dragFrom < 0)
        {
            return;
        }

        slots[dragFrom].SetDimmed(false);
        dragFrom = -1;
        dragIcon.gameObject.SetActive(false);
    }
}