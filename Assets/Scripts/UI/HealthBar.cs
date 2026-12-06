using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image fillImage;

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
        fillImage.fillAmount = current / max;
    }
}