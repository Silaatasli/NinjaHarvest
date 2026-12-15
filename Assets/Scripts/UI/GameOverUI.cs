using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameStats stats;
    [SerializeField] private VictoryCinematic victoryCinematic;
    [SerializeField] private float fadeTime = 1f;
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject summaryPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text reasonText;
    [SerializeField] private TMP_Text summaryValues;
    [SerializeField] private Button summaryButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button backButton;

    private void OnEnable()
    {
        victoryCinematic.Finished += HandleWon;
        gameManager.GameLost += HandleLost;
        summaryButton.onClick.AddListener(ShowSummary);
        backButton.onClick.AddListener(HideSummary);
        restartButton.onClick.AddListener(gameManager.Restart);
        mainMenuButton.onClick.AddListener(gameManager.ReturnToMenu);
    }

    private void OnDisable()
    {
        victoryCinematic.Finished -= HandleWon;
        gameManager.GameLost -= HandleLost;
        summaryButton.onClick.RemoveListener(ShowSummary);
        backButton.onClick.RemoveListener(HideSummary);
        restartButton.onClick.RemoveListener(gameManager.Restart);
        mainMenuButton.onClick.RemoveListener(gameManager.ReturnToMenu);
    }

    private void Start()
    {
        panel.SetActive(false);
    }

    private void HandleWon()
    {
        Show("You Win!", "The magic sunflower bloomed!");
    }

    private void HandleLost(string reason)
    {
        Show("Game Over", reason);
    }

    private void Show(string title, string reason)
    {
        Time.timeScale = 0f;
        titleText.text = title;
        reasonText.text = reason;
        panel.SetActive(true);
        HideSummary();
        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        CanvasGroup group = panel.GetComponent<CanvasGroup>();
        if (group == null) group = panel.AddComponent<CanvasGroup>();

        group.interactable = false;
        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / fadeTime)
        {
            group.alpha = t;
            yield return null;
        }

        group.alpha = 1f;
        group.interactable = true;
    }

    private void ShowSummary()
    {
        summaryValues.text =
            $"{gameManager.NightsSurvived} / {gameManager.TotalNights}\n" +
            $"{stats.GoldEarned}\n" +
            $"{stats.CropsHarvested}\n" +
            $"{stats.MonstersDefeated}\n" +
            $"{stats.FenceRepairs}";
        mainPanel.SetActive(false);
        summaryPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(backButton.gameObject);
    }

    private void HideSummary()
    {
        summaryPanel.SetActive(false);
        mainPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(summaryButton.gameObject);
    }
}