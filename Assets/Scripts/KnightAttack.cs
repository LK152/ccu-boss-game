using Mirror;
using UnityEngine;
using System.Collections;

public class KnightAttack : MonoBehaviour
{
    public BoxCollider weaponCollider;

    public float attackDelay = 0.2f;
    public float attackDuration = 0.2f;
    public float attackCooldown = 0.4f;

    private bool canAttack = true;
    private WarriorAnimsFREE.WarriorController warriorController;
    private NetworkAnimator networkAnimator;

    void Awake()
    {
        if (weaponCollider != null)
            weaponCollider.enabled = false;
        warriorController = GetComponent<WarriorAnimsFREE.WarriorController>();
        networkAnimator = GetComponent<NetworkAnimator>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            networkAnimator?.SetTrigger("Trigger");
            StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        canAttack = false;

        float speed = warriorController != null ? warriorController.attackSpeedMultiplier : 1f;

        yield return new WaitForSeconds(attackDelay / speed);

        weaponCollider.enabled = true;

        yield return new WaitForSeconds(attackDuration / speed);

        weaponCollider.enabled = false;

        yield return new WaitForSeconds(attackCooldown / speed);

        canAttack = true;
    }
}
