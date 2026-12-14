using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenuUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Shop shop;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private SettingsUI settings;

    private void OnEnable()
    {
        resumeButton.onClick.AddListener(Resume);
        settingsButton.onClick.AddListener(OpenSettings);
        mainMenuButton.onClick.AddListener(gameManager.ReturnToMenu);
    }

    private void OnDisable()
    {
        resumeButton.onClick.RemoveListener(Resume);
        settingsButton.onClick.RemoveListener(OpenSettings);
        mainMenuButton.onClick.RemoveListener(gameManager.ReturnToMenu);
    }

    private void Start()
    {
        panel.SetActive(false);
    }

    private void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (!gameManager.IsPlaying || shop.IsOpen || settings.IsOpen) return;
        if (shop.ClosedFrame == Time.frameCount || settings.ClosedFrame == Time.frameCount) return;

        if (gameManager.IsPaused) Resume();
        else Pause();
    }

    private void Pause()
    {
        gameManager.SetPaused(true);
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
    }

    private void Resume()
    {
        panel.SetActive(false);
        gameManager.SetPaused(false);
    }

    private void OpenSettings()
    {
        settings.Open(panel, settingsButton.gameObject);
    }
}