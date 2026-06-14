using UnityEngine;
using UnityEngine.SceneManagement;

public class UIClickSound : MonoBehaviour
{
    public AudioClip clickSound;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && SceneManager.GetActiveScene().name != "GameScene")
            audioSource.PlayOneShot(clickSound, AudioManager.GetSFXVolume());
    }
}
