using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopRowUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private GameObject costCoin;
    [SerializeField] private Button button;

    private static readonly Color CostColor = new Color(0.7f, 0.47f, 0.05f);
    private static readonly Color TooExpensiveColor = new Color(0.75f, 0.15f, 0.1f);

    public void Setup(Sprite sprite, string label, int cost, bool affordable, Action onClick)
    {
        icon.sprite = sprite;
        nameText.text = label;

        bool hasCost = cost >= 0;
        costCoin.SetActive(hasCost);
        costText.text = hasCost ? cost.ToString() : "";
        costText.color = affordable ? CostColor : TooExpensiveColor;

        button.interactable = onClick != null;
        button.onClick.RemoveAllListeners();
        if (onClick != null) button.onClick.AddListener(() => onClick());
    }
}