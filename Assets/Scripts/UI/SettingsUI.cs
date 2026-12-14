using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button backButton;
    [SerializeField] private MusicPlayer musicPlayer;
    [SerializeField] private SfxPlayer sfxPlayer;

    private GameObject returnPanel;
    private GameObject returnSelection;

    public bool IsOpen => panel.activeSelf;
    public int ClosedFrame { get; private set; } = -1;

    private void OnEnable()
    {
        musicSlider.onValueChanged.AddListener(HandleMusicChanged);
        sfxSlider.onValueChanged.AddListener(HandleSfxChanged);
        backButton.onClick.AddListener(Close);
    }

    private void OnDisable()
    {
        musicSlider.onValueChanged.RemoveListener(HandleMusicChanged);
        sfxSlider.onValueChanged.RemoveListener(HandleSfxChanged);
        backButton.onClick.RemoveListener(Close);
    }

    private void Start()
    {
        musicSlider.SetValueWithoutNotify(AudioPrefs.Music);
        sfxSlider.SetValueWithoutNotify(AudioPrefs.Sfx);
        panel.SetActive(false);
    }

    private void Update()
    {
        if (IsOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Close();
        }
    }

    public void Open(GameObject from, GameObject selectOnReturn)
    {
        returnPanel = from;
        returnSelection = selectOnReturn;
        returnPanel.SetActive(false);
        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(musicSlider.gameObject);
    }

    private void Close()
    {
        ClosedFrame = Time.frameCount;
        panel.SetActive(false);
        returnPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(returnSelection);
    }

    private void HandleMusicChanged(float value)
    {
        AudioPrefs.Music = value;
        musicPlayer.SetVolume(value);
    }

    private void HandleSfxChanged(float value)
    {
        AudioPrefs.Sfx = value;
        sfxPlayer.SetVolume(value);
    }
}