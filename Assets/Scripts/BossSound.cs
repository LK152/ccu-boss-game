using UnityEngine;

public class BossSound : MonoBehaviour
{
    public AudioClip attackClip;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayAttackSound()
    {
        if (attackClip != null)
        {
            audioSource.PlayOneShot(
                attackClip,
                AudioManager.GetSFXVolume()
            );
        }
    }
}