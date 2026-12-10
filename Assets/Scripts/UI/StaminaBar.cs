using UnityEngine;
using UnityEngine.UI;

public class StaminaBar : MonoBehaviour
{
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private Image fill;

    private void OnEnable()
    {
        movement.StaminaChanged += HandleChanged;
    }

    private void OnDisable()
    {
        movement.StaminaChanged -= HandleChanged;
    }

    private void HandleChanged(float current, float max)
    {
        fill.fillAmount = current / max;
    }
}