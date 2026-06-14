using UnityEngine;

// 純本地音量倉庫，不走網路。BGM 轉發給 BGMManager，SFX 各自在播放時讀取。
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public static float BGMVolume { get; private set; } = 1f;
    public static float SFXVolume { get; private set; } = 1f;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BGMVolume = PlayerPrefs.GetFloat("VolumeBGM", 1f);
        SFXVolume = PlayerPrefs.GetFloat("VolumeSFX", 1f);
    }

    public static void SetBGMVolume(float value)
    {
        BGMVolume = value;
        PlayerPrefs.SetFloat("VolumeBGM", value);
        if (BGMManager.Instance != null)
            BGMManager.Instance.SetVolume(value);
    }

    public static void SetSFXVolume(float value)
    {
        SFXVolume = value;
        PlayerPrefs.SetFloat("VolumeSFX", value);
    }

    public static float GetSFXVolume() => SFXVolume;
    public static float GetBGMVolume() => BGMVolume;
}
