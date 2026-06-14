using UnityEngine;
using System.Collections;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 15f;

    [Header("Burst")]
    public int bulletCount = 5;
    public float delay = 0.1f;

    [Header("Ammo System")]
    public int maxAmmo = 3;
    public float reloadTime = 3f;

    private int currentAmmo;
    private bool canShoot = true;

    public int CurrentAmmo => currentAmmo;
    public int MaxAmmo => maxAmmo;

    void Start()
    {
        currentAmmo = maxAmmo;
        StartCoroutine(ReloadAmmo());
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canShoot && currentAmmo > 0)
        {
            currentAmmo--;
            Debug.Log("Ammo: " + currentAmmo);

            StartCoroutine(ShootBurst());
        }
    }

    IEnumerator ShootBurst()
    {
        canShoot = false;

        for (int i = 0; i < bulletCount; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            Rigidbody rb = bullet.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.linearVelocity = firePoint.forward * bulletSpeed;
            }

            yield return new WaitForSeconds(delay);
        }

        canShoot = true;
    }

    IEnumerator ReloadAmmo()
    {
        while (true)
        {
            if (currentAmmo < maxAmmo)
            {
                yield return new WaitForSeconds(reloadTime);
                currentAmmo++;
                Debug.Log("Reloaded! Ammo: " + currentAmmo);
            }
            else
            {
                yield return null;
            }
        }
    }
}
