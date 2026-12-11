using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class PixelTextOutline : MonoBehaviour
{
    [SerializeField] private Color outlineColor = Color.black;
    [SerializeField] private float thickness = 3f;

    private static readonly Vector2[] Directions =
    {
        new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1),
        new Vector2(1, 1), new Vector2(-1, 1), new Vector2(1, -1), new Vector2(-1, -1)
    };

    private TMP_Text label;
    private TMP_Text[] copies;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
        copies = new TMP_Text[Directions.Length];
        RectTransform source = (RectTransform)transform;

        for (int i = 0; i < Directions.Length; i++)
        {
            GameObject copy = new GameObject(name + " Outline", typeof(RectTransform));
            copy.transform.SetParent(transform.parent, false);
            copy.transform.SetSiblingIndex(transform.GetSiblingIndex());

            RectTransform rect = (RectTransform)copy.transform;
            rect.anchorMin = source.anchorMin;
            rect.anchorMax = source.anchorMax;
            rect.pivot = source.pivot;
            rect.sizeDelta = source.sizeDelta;
            rect.anchoredPosition = source.anchoredPosition + Directions[i] * thickness;

            TextMeshProUGUI text = copy.AddComponent<TextMeshProUGUI>();
            text.font = label.font;
            text.fontSize = label.fontSize;
            text.alignment = label.alignment;
            text.characterSpacing = label.characterSpacing;
            text.wordSpacing = label.wordSpacing;
            text.color = outlineColor;
            text.raycastTarget = false;
            copies[i] = text;
        }
    }

    private void LateUpdate()
    {
        if (copies[0].text == label.text)
        {
            return;
        }

        foreach (TMP_Text copy in copies)
        {
            copy.text = label.text;
        }
    }
}
