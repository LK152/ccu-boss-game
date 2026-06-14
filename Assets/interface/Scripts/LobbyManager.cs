using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private Button playButton;
    [SerializeField] private Button toSettingButton;
    [SerializeField] private GameObject warningPanel;
    [SerializeField] private TextMeshProUGUI warningText;
    [SerializeField] private string emptyNameWarning = "請輸入玩家名稱";

    private void Start()
    {
        playerNameInput.text = PlayerPrefs.GetString("PlayerName", "");

        playButton.onClick.AddListener(OnPlayClicked);
        toSettingButton.onClick.AddListener(OnToSettingClicked);

        SetWarningVisible(false);
    }

    private void OnPlayClicked()
    {
        string playerName = playerNameInput.text.Trim();
        if (string.IsNullOrEmpty(playerName))
        {
            ShowWarning(emptyNameWarning);
            return;
        }

        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save();
        SceneLoader.LoadRoom();
    }

    private void OnToSettingClicked()
    {
        if (SettingsManager.Instance != null)
            SettingsManager.Instance.Open();
        else
            Debug.LogError("[LobbyManager] SettingsManager.Instance is null — 請確認 SettingManager.prefab 已在場景中且腳本參照未斷。");
    }

    private void ShowWarning(string message)
    {
        if (warningText == null) return;
        warningText.text = message;
        SetWarningVisible(true);
    }

    private void SetWarningVisible(bool visible)
    {
        if (warningPanel != null)
            warningPanel.SetActive(visible);
        else if (warningText != null)
            warningText.gameObject.SetActive(visible);
    }
}
