using TMPro;
using UnityEngine;

public class GameEndLabel : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private TMP_Text label;

    private void OnEnable()
    {
        gameManager.GameWon += HandleWon;
        gameManager.GameLost += HandleLost;
    }

    private void OnDisable()
    {
        gameManager.GameWon -= HandleWon;
        gameManager.GameLost -= HandleLost;
    }

    private void Start()
    {
        label.text = "";
    }

    private void HandleWon()
    {
        label.text = "The sunflower bloomed!";
        Time.timeScale = 0f;
    }

    private void HandleLost(string reason)
    {
        label.text = $"Game Over\n<size=32>{reason}</size>";
        Time.timeScale = 0f;
    }
}