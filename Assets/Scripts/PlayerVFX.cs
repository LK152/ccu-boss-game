using UnityEngine;

public class PlayerVFX : MonoBehaviour
{
    [Header("Effect Objects")]
    public ParticleSystem healVFX;
    public ParticleSystem damageBoostVFX;
    public ParticleSystem speedBoostVFX;
    public GameObject shieldVFX;

    public void PlayHeal()
    {
        healVFX?.Play();
    }

    public void SetDamageBoost(bool on)
    {
        SetLoop(damageBoostVFX, on);
    }

    public void SetSpeedBoost(bool on)
    {
        SetLoop(speedBoostVFX, on);
    }

    public void SetShield(bool on)
    {
        shieldVFX?.SetActive(on);
    }

    private void SetLoop(ParticleSystem ps, bool on)
    {
        if (ps == null) return;
        if (on) ps.Play();
        else ps.Stop();
    }
}
