using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    public AudioClip menuMusic;
    public AudioClip battleMusic;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        audioSource.volume = PlayerPrefs.GetFloat("VolumeBGM", 1f);
        audioSource.clip = menuMusic;
        audioSource.Play();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 重新套用音量（PlayerPrefs 已是最新值）
        audioSource.volume = PlayerPrefs.GetFloat("VolumeBGM", 1f);

        if (scene.name == "GameScene")
        {
            if (audioSource.clip != battleMusic)
            {
                audioSource.clip = battleMusic;
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.clip != menuMusic)
            {
                audioSource.clip = menuMusic;
                audioSource.Play();
            }
        }
    }

    public void SetVolume(float value)
    {
        audioSource.volume = value;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
