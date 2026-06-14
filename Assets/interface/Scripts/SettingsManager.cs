using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TextMeshProUGUI bgmValueText;
    [SerializeField] private TextMeshProUGUI sfxValueText;
    [SerializeField] private Button closeButton;

    private const string KeyBGM = "VolumeBGM";
    private const string KeySFX = "VolumeSFX";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        settingsPanel.SetActive(false);
    }

    private void Start()
    {
        bgmSlider.value = PlayerPrefs.GetFloat(KeyBGM, 1f);
        sfxSlider.value = PlayerPrefs.GetFloat(KeySFX, 1f);

        UpdateBGMText(bgmSlider.value);
        UpdateSFXText(sfxSlider.value);

        bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        closeButton.onClick.AddListener(Close);

        AudioManager.SetBGMVolume(bgmSlider.value);
        AudioManager.SetSFXVolume(sfxSlider.value);
    }

    private void Update()
    {
        if (settingsPanel.activeSelf && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Open() => settingsPanel.SetActive(true);
    public void Close() => settingsPanel.SetActive(false);

    private void OnBGMChanged(float value)
    {
        PlayerPrefs.SetFloat(KeyBGM, value);
        AudioManager.SetBGMVolume(value);
        UpdateBGMText(value);
    }

    private void OnSFXChanged(float value)
    {
        PlayerPrefs.SetFloat(KeySFX, value);
        AudioManager.SetSFXVolume(value);
        UpdateSFXText(value);
    }

    private void UpdateBGMText(float value) =>
        bgmValueText.text = $"{Mathf.RoundToInt(value * 100)}%";

    private void UpdateSFXText(float value) =>
        sfxValueText.text = $"{Mathf.RoundToInt(value * 100)}%";
}
