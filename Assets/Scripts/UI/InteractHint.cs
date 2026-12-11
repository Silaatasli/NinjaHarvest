using TMPro;
using UnityEngine;

public class InteractHint : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color warningColor = new Color(1f, 0.45f, 0.4f);

    private void Start()
    {
        Hide();
    }

    public void Show(string text, bool warning = false)
    {
        label.text = text;
        label.color = warning ? warningColor : normalColor;
    }

    public void Hide()
    {
        label.text = "";
    }
}