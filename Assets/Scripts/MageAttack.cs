using Mirror;
using UnityEngine;
using System.Collections;

public class MageAttack : NetworkBehaviour
{
    public GameObject magicBallPrefab;
    public Transform firePoint;
    public float magicBallSpeed = 20f;
    public float attackCooldown = 0.5f;
    public float attackDelay = 0.7f;

    private bool canAttack = true;
    private WarriorAnimsFREE.WarriorController warriorController;
    private NetworkAnimator networkAnimator;

    void Start()
    {
        warriorController = GetComponent<WarriorAnimsFREE.WarriorController>();
        networkAnimator = GetComponent<NetworkAnimator>();
    }

    void Update()
    {
        if (!isOwned) return;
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
        CmdSpawnMagicBall(firePoint.position, firePoint.rotation);
        yield return new WaitForSeconds(attackCooldown / speed);
        canAttack = true;
    }

    [Command]
    void CmdSpawnMagicBall(Vector3 pos, Quaternion rot)
    {
        GameObject ball = Instantiate(magicBallPrefab, pos, rot);
        MagicBallDamage ballDamage = ball.GetComponent<MagicBallDamage>();
        if (ballDamage != null) ballDamage.speed = magicBallSpeed;
        NetworkServer.Spawn(ball);
    }
}
