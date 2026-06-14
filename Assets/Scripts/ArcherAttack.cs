using Mirror;
using UnityEngine;
using System.Collections;

public class ArcherAttack : NetworkBehaviour
{
    public GameObject arrowPrefab;
    public Transform firePoint;
    public float arrowSpeed = 20f;
    public float cooldown = 0.1f;
    public float shootDelay = 0.3f;

    private float nextShootTime;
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
        if (Input.GetMouseButtonDown(0) && Time.time >= nextShootTime)
        {
            float speed = warriorController != null ? warriorController.attackSpeedMultiplier : 1f;
            networkAnimator?.SetTrigger("Trigger");
            StartCoroutine(ShootArrow(speed));
            nextShootTime = Time.time + cooldown / speed;
        }
    }

    IEnumerator ShootArrow(float animSpeed)
    {
        yield return new WaitForSeconds(shootDelay / animSpeed);
        CmdSpawnArrow(firePoint.position, firePoint.rotation);
    }

    [Command]
    void CmdSpawnArrow(Vector3 pos, Quaternion rot)
    {
        GameObject arrow = Instantiate(arrowPrefab, pos, rot);
        ArrowDamage arrowDamage = arrow.GetComponent<ArrowDamage>();
        if (arrowDamage != null) arrowDamage.speed = arrowSpeed;
        NetworkServer.Spawn(arrow);
    }
}
