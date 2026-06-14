using UnityEngine;

public class ItemSound : MonoBehaviour
{
    public AudioClip useClip;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayUseSound()
    {
        audioSource.PlayOneShot(useClip, AudioManager.GetSFXVolume());
    }
}