using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class ButtonSound : MonoBehaviour, IPointerClickHandler, ISubmitHandler
{
    public static event Action Clicked;

    private Selectable selectable;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (selectable.interactable) Clicked?.Invoke();
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (selectable.interactable) Clicked?.Invoke();
    }
}