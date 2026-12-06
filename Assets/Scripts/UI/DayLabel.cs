using TMPro;
using UnityEngine;

public class DayLabel : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        gameManager.DayStarted += HandleDayStarted;
        gameManager.NightStarted += HandleNightStarted;
    }

    private void OnDisable()
    {
        gameManager.DayStarted -= HandleDayStarted;
        gameManager.NightStarted -= HandleNightStarted;
    }

    private void HandleDayStarted(int day)
    {
        label.text = $"Day {day}";
    }

    private void HandleNightStarted(int night)
    {
        label.text = $"Night {night}";
    }
}