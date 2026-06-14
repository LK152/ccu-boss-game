using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHP = 100;
    public int currentHP;

    [Header("Auto Heal")]
    public float healDelay = 5f;     // �X����}�l�^��
    public int healAmount = 5;       // �C���^�h��
    public float healInterval = 1f;  // �X���^�@��

    private float lastDamageTime;
    private float healTimer;
    private PlayerInventory inventory;

    void Start()
    {
        currentHP = maxHP;
        lastDamageTime = Time.time;
        inventory = GetComponent<PlayerInventory>();
    }

    void Update()
    {
        if (currentHP >= maxHP) return;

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

    public void TakeDamage(int damage)
    {
        if (inventory != null && inventory.ConsumeShield())
            return;

        currentHP -= damage;

        if (currentHP < 0)
            currentHP = 0;

        // �Q���N���m�ɶ�
        lastDamageTime = Time.time;
        healTimer = 0f;

        //Debug.Log(gameObject.name + " HP = " + currentHP);

        if (currentHP == 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHP += amount;

        if (currentHP > maxHP)
            currentHP = maxHP;

        //Debug.Log(gameObject.name + " Heal = " + currentHP);
    }

    void Die()
    {
        Debug.Log(gameObject.name + " died");
        gameObject.SetActive(false);

        GameResultUI resultUI = FindObjectOfType<GameResultUI>();

        if (resultUI == null) return;

        if (CompareTag("Boss"))
        {
            resultUI.ShowWin();
        }

        if (CompareTag("Player"))
        {
            resultUI.ShowLose();
        }
    }

    public float GetHPRatio()
    {
        return (float)currentHP / maxHP;
    }
}