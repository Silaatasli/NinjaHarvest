using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotbarSlotUI : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private GameObject selectedFrame;

    public event Action<HotbarSlotUI> Clicked;
    public event Action<HotbarSlotUI> DragStarted;
    public event Action<PointerEventData> Dragging;
    public event Action DragEnded;
    public event Action<HotbarSlotUI> DroppedOn;

    public void Show(InventorySlot slot)
    {
        if (slot.IsEmpty)
        {
            icon.enabled = false;
            countText.text = "";
            return;
        }

        icon.enabled = true;
        icon.sprite = slot.item.Icon;
        countText.text = slot.count > 1 ? slot.count.ToString() : "";
    }

    public void SetSelected(bool selected)
    {
        selectedFrame.SetActive(selected);
    }

    public void SetDimmed(bool dimmed)
    {
        icon.color = dimmed ? new Color(1f, 1f, 1f, 0.35f) : Color.white;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Clicked?.Invoke(this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        DragStarted?.Invoke(this);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Dragging?.Invoke(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragEnded?.Invoke();
    }

    public void OnDrop(PointerEventData eventData)
    {
        DroppedOn?.Invoke(this);
    }
}