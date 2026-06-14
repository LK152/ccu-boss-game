using Mirror;
using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    [SerializeField] private int damage = 50;

    private NetworkPlayerSetup networkPlayerSetup;

    void Awake()
    {
        networkPlayerSetup = GetComponentInParent<NetworkPlayerSetup>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Boss"))
        {
            PlayerInventory inventory = GetComponentInParent<PlayerInventory>();
            int finalDamage = inventory != null ? Mathf.RoundToInt(damage * inventory.DamageMultiplier) : damage;

            NetworkIdentity targetId = other.GetComponent<NetworkIdentity>();
            if (networkPlayerSetup != null && targetId != null)
                networkPlayerSetup.CmdApplyDamage(targetId, finalDamage);
        }
        else if (other.CompareTag("Box"))
        {
            NetworkIdentity targetId = other.GetComponent<NetworkIdentity>();
            if (networkPlayerSetup != null && targetId != null)
                networkPlayerSetup.CmdApplyDamage(targetId, 0);
            else
                other.GetComponent<BoxHealth>()?.TakeDamage();
        }
    }
}
