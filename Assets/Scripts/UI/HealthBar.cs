using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image fillImage;

    [Header("Damage flash (optional)")]
    [SerializeField] private bool flashOnDamage;
    [SerializeField] private Color flashColor = new Color(1f, 0.3f, 0.25f);
    [SerializeField] private float flashDuration = 0.4f;

    private Color normalColor;
    private float lastValue;
    private float flashTimer;

    private void Awake()
    {
        normalColor = fillImage.color;
    }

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
        lastValue = health.Current;
        HandleChanged(health.Current, health.Max);
    }

    private void Update()
    {
        if (flashTimer <= 0f) return;

        flashTimer -= Time.unscaledDeltaTime;
        fillImage.color = flashTimer > 0f ? flashColor : normalColor;
    }

    private void HandleChanged(float current, float max)
    {
        fillImage.fillAmount = current / max;

        if (flashOnDamage && current < lastValue)
        {
            flashTimer = flashDuration;
            fillImage.color = flashColor;
        }
        lastValue = current;
    }
}
