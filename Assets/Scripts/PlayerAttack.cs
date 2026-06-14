using Mirror;
using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public BoxCollider swordCollider;

    private bool isAttacking;

    public float attackDelay = 0.8f;
    public float attackDuration = 0.2f;
    public float attackCooldown = 0.6f;

    private bool canAttack = true;
    private WarriorAnimsFREE.WarriorController warriorController;
    private NetworkAnimator networkAnimator;

    void Awake()
    {
        swordCollider.enabled = false;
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

        swordCollider.enabled = true;

        yield return new WaitForSeconds(attackDuration / speed);

        swordCollider.enabled = false;

        yield return new WaitForSeconds(attackCooldown / speed);

        canAttack = true;
    }
}
