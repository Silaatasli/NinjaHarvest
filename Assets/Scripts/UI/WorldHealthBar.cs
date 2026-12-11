using UnityEngine;

public class WorldHealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Transform fill;
    [SerializeField] private SpriteRenderer fillRenderer;
    [SerializeField] private float width = 1f;
    [SerializeField] private Color fullColor = new Color(0.45f, 0.85f, 0.35f);
    [SerializeField] private Color lowColor = new Color(0.9f, 0.3f, 0.25f);

    private void OnEnable()
    {
        health.Changed += HandleChanged;
    }

    private void OnDisable()
    {
        health.Changed -= HandleChanged;
    }

    private void Start()
    {
        HandleChanged(health.Current, health.Max);
    }

    private void HandleChanged(float current, float max)
    {
        float ratio = max > 0f ? current / max : 0f;
        float spriteWidth = fillRenderer.sprite.bounds.size.x;
        Vector3 scale = fill.localScale;
        scale.x = width * ratio / spriteWidth;
        fill.localScale = scale;
        fill.localPosition = new Vector3(-width / 2f + width * ratio / 2f, fill.localPosition.y, 0f);
        fillRenderer.color = Color.Lerp(lowColor, fullColor, ratio);
    }
}