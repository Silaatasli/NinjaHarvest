using TMPro;
using UnityEngine;

public class GoldLabel : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private TMP_Text label;
    [SerializeField] private RectTransform icon;
    [SerializeField] private float iconSpacing = 8f;

    private void OnEnable()
    {
        wallet.Changed += HandleChanged;
        HandleChanged(wallet.Gold);
    }

    private void OnDisable()
    {
        wallet.Changed -= HandleChanged;
    }

    private void HandleChanged(int gold)
    {
        label.text = gold.ToString();

        float textWidth = label.GetPreferredValues(label.text).x;
        icon.anchoredPosition = new Vector2(-textWidth - iconSpacing, icon.anchoredPosition.y);
    }
}