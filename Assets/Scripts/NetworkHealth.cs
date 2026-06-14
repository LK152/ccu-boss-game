using Mirror;
using UnityEngine;

public class NetworkHealth : NetworkBehaviour
{
    [SerializeField] private int startingMaxHP = 100;

    [SyncVar] public int maxHP = 100;

    [Header("Auto Heal")]
    public float healDelay = 5f;
    public int healAmount = 5;
    public float healInterval = 1f;

    [SyncVar] public int currentHP;

    private float lastDamageTime;
    private float healTimer;
    private PlayerInventory inventory;

    public override void OnStartServer()
    {
        if (!CompareTag("Boss"))
        {
            maxHP = startingMaxHP;
        }
        currentHP = maxHP;
        lastDamageTime = Time.time;
        inventory = GetComponent<PlayerInventory>();
    }

    private void Update()
    {
        if (!isServer || currentHP >= maxHP) return;

        if (Time.time - lastDamageTime >= healDelay)
        {
            healTimer += Time.deltaTime;
            if (healTimer >= healInterval)
            {
                Heal(healAmount);
                healTimer = 0f;
            }
        }
    }

    [Server]
    public void TakeDamage(int damage)
    {
        if (currentHP <= 0) return;
        if (inventory != null && inventory.ConsumeShield())
            return;

        currentHP = Mathf.Max(0, currentHP - damage);
        lastDamageTime = Time.time;
        healTimer = 0f;

        if (currentHP == 0)
        {
            if (CompareTag("Player"))
                TargetRpcOnPlayerDied(netIdentity.connectionToClient);
            RpcSetInactive();
            NetworkGameResult result = FindObjectOfType<NetworkGameResult>();
            if (result != null)
            {
                if (CompareTag("Boss"))
                {
                    result.RpcShowWin();
                }
                else if (CompareTag("Player"))
                {
                    bool anyAlive = false;
                    foreach (NetworkHealth h in FindObjectsOfType<NetworkHealth>())
                    {
                        if (h.CompareTag("Player") && h.currentHP > 0)
                        {
                            anyAlive = true;
                            break;
                        }
                    }
                    if (!anyAlive) result.RpcShowLose();
                }
            }
        }
    }

    [Server]
    public void Heal(int amount)
    {
        currentHP = Mathf.Min(maxHP, currentHP + amount);
    }

    [TargetRpc]
    private void TargetRpcOnPlayerDied(NetworkConnectionToClient conn)
    {
        GetComponent<NetworkPlayerSetup>()?.SwitchCameraToBoss();
    }

    [ClientRpc]
    private void RpcSetInactive() => gameObject.SetActive(false);

    public float GetHPRatio() => maxHP > 0 ? (float)currentHP / maxHP : 0f;
}
