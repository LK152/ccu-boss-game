using UnityEngine;
using TMPro;

public class AmmoUI : MonoBehaviour
{
    public PlayerShoot playerShoot;
    public TMP_Text ammoText;

    void Update()
    {
        if (playerShoot == null || ammoText == null) return;

        ammoText.text = "Ammo: " + playerShoot.CurrentAmmo + " / " + playerShoot.MaxAmmo;
    }
}