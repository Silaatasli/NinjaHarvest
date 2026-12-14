using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    private const string VolumeKey = "MasterVolume";

    [SerializeField] private GameObject panel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Button backButton;

    private GameObject returnPanel;
    private GameObject returnSelection;

    public bool IsOpen => panel.activeSelf;
    public int ClosedFrame { get; private set; } = -1;

    private void Awake()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
    }

    private void OnEnable()
    {
        volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
        backButton.onClick.AddListener(Close);
    }

    private void OnDisable()
    {
        volumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);
        backButton.onClick.RemoveListener(Close);
    }

    private void Start()
    {
        volumeSlider.SetValueWithoutNotify(AudioListener.volume);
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
        EventSystem.current.SetSelectedGameObject(volumeSlider.gameObject);
    }

    private void Close()
    {
        ClosedFrame = Time.frameCount;
        panel.SetActive(false);
        returnPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(returnSelection);
    }

    private void HandleVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }
}