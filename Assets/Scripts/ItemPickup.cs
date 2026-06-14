using Mirror;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemType itemType;
    public float lifetime = 20f;

    void Start()
    {
        if (NetworkServer.active)
            Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        NetworkIdentity id = other.GetComponent<NetworkIdentity>();
        if (id == null || !id.isOwned) return;

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();
        if (inventory != null)
            inventory.PickupItem(this);
    }
}
