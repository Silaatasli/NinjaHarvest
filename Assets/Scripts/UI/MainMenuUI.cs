using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject panel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private SettingsUI settings;
    [SerializeField] private GameObject[] hiddenDuringMenu;

    private void OnEnable()
    {
        playButton.onClick.AddListener(Play);
        settingsButton.onClick.AddListener(OpenSettings);
        quitButton.onClick.AddListener(Quit);
    }

    private void OnDisable()
    {
        playButton.onClick.RemoveListener(Play);
        settingsButton.onClick.RemoveListener(OpenSettings);
        quitButton.onClick.RemoveListener(Quit);
    }

    private void Start()
    {
        if (GameManager.SkipMenuOnLoad)
        {
            GameManager.SkipMenuOnLoad = false;
            Play();
            return;
        }

        Time.timeScale = 0f;
        SetHudVisible(false);
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(playButton.gameObject);
    }

    private void Play()
    {
        panel.SetActive(false);
        SetHudVisible(true);
        gameManager.StartGame();
    }

    private void OpenSettings()
    {
        settings.Open(panel, settingsButton.gameObject);
    }

    private void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void SetHudVisible(bool visible)
    {
        foreach (GameObject item in hiddenDuringMenu)
        {
            item.SetActive(visible);
        }
    }
}