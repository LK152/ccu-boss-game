using Mirror;
using UnityEngine;
using System.Collections;
using WarriorAnimsFREE;

public class PlayerInventory : NetworkBehaviour
{
    [Header("Pickup Settings")]
    public float replaceCooldown = 1f;

    [Header("Effect Durations")]
    public float damageBoostDuration = 10f;
    public float speedBoostDuration = 10f;

    [Header("Effect Values")]
    public float damageMultiplierValue = 1.5f;
    public float speedMultiplierValue = 2f;
    public int healAmount = 100;

    public ItemType? HeldItem { get; private set; }
    public float DamageMultiplier { get; private set; } = 1f;

    [SyncVar(hook = nameof(OnShieldChanged))]
    private bool isShielded;
    public bool IsShielded => isShielded;

    private float lastReplaceTime = -999f;
    private NetworkHealth playerHealth;
    private WarriorMovementController warriorMovementController;
    private PlayerVFX playerVFX;
    private NetworkPlayerSetup networkPlayerSetup;

    private bool isSpeedBoosted = false;
    private float baseRunSpeed;

    void Awake()
    {
        playerHealth = GetComponent<NetworkHealth>();
        warriorMovementController = GetComponent<WarriorMovementController>();
        playerVFX = GetComponent<PlayerVFX>();
        networkPlayerSetup = GetComponent<NetworkPlayerSetup>();
    }

    void Update()
    {
        if (!isOwned) return;
        if (Input.GetKeyDown(KeyCode.F) && HeldItem.HasValue)
            UseItem();
    }

    void OnShieldChanged(bool _, bool newVal)
    {
        playerVFX?.SetShield(newVal);
    }

    public void PickupItem(ItemPickup item)
    {
        bool canReplace = !HeldItem.HasValue || Time.time - lastReplaceTime >= replaceCooldown;
        if (!canReplace) return;

        HeldItem = item.itemType;
        lastReplaceTime = Time.time;
        Debug.Log("Picked up: " + HeldItem);

        NetworkIdentity itemId = item.GetComponent<NetworkIdentity>();
        if (networkPlayerSetup != null && itemId != null)
            networkPlayerSetup.CmdDestroyItem(itemId);
        else
            Destroy(item.gameObject);
    }

    [Server]
    public bool ConsumeShield()
    {
        if (!isShielded) return false;
        isShielded = false;
        Debug.Log("Shield absorbed damage!");
        return true;
    }

    void UseItem()
    {
        ItemType type = HeldItem.Value;
        HeldItem = null;

        switch (type)
        {
            case ItemType.Heal:
                CmdHealSelf();
                break;
            case ItemType.DamageBoost:
                StopCoroutine("ApplyDamageBoost");
                StartCoroutine("ApplyDamageBoost");
                break;
            case ItemType.SpeedBoost:
                StopCoroutine("ApplySpeedBoost");
                StartCoroutine("ApplySpeedBoost");
                break;
            case ItemType.Shield:
                CmdActivateShield();
                break;
            case ItemType.UltimateRefresh:
                Debug.Log("Ultimate refreshed (not yet implemented)");
                break;
        }
        GetComponent<ItemSound>().PlayUseSound();
        Debug.Log("Used item: " + type);
    }

    [Command]
    private void CmdHealSelf()
    {
        playerHealth?.Heal(healAmount);
        RpcPlayHealVFX();
    }

    [Command]
    private void CmdActivateShield()
    {
        isShielded = true;
    }

    [Command]
    private void CmdBroadcastDamageBoost(bool on)
    {
        RpcSetDamageBoost(on);
    }

    [Command]
    private void CmdBroadcastSpeedBoost(bool on)
    {
        RpcSetSpeedBoost(on);
    }

    [ClientRpc]
    private void RpcPlayHealVFX()
    {
        playerVFX?.PlayHeal();
    }

    [ClientRpc]
    private void RpcSetDamageBoost(bool on)
    {
        playerVFX?.SetDamageBoost(on);
    }

    [ClientRpc]
    private void RpcSetSpeedBoost(bool on)
    {
        playerVFX?.SetSpeedBoost(on);
    }

    IEnumerator ApplyDamageBoost()
    {
        DamageMultiplier = damageMultiplierValue;
        CmdBroadcastDamageBoost(true);
        yield return new WaitForSeconds(damageBoostDuration);
        DamageMultiplier = 1f;
        CmdBroadcastDamageBoost(false);
    }

    IEnumerator ApplySpeedBoost()
    {
        if (warriorMovementController == null) yield break;
        if (!isSpeedBoosted)
            baseRunSpeed = warriorMovementController.runSpeed;
        isSpeedBoosted = true;
        warriorMovementController.runSpeed = baseRunSpeed * speedMultiplierValue;
        CmdBroadcastSpeedBoost(true);
        yield return new WaitForSeconds(speedBoostDuration);
        warriorMovementController.runSpeed = baseRunSpeed;
        isSpeedBoosted = false;
        CmdBroadcastSpeedBoost(false);
    }
}
