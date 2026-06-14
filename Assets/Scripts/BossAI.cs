using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    public Transform target;

    public enum BossDifficulty
    {
        Easy,
        Normal,
        Hard
    }

    [Header("Difficulty")]
    public BossDifficulty difficulty = BossDifficulty.Normal;

    public Transform player;

    [Header("Stats")]
    public float moveSpeed;
    public float attackDistance = 2.5f;

    public int damage;
    public float attackCooldown;

    [Header("Hard Charge Attack")]
    public bool canCharge = false;
    public float chargeInterval = 10f;
    public float chargePrepareTime = 2f;
    public float chargeSpeed = 12f;
    public float chargeDuration = 0.8f;
    public int chargeDamage = 60;

    [Header("Hard Bullet Shoot")]
    public bool canShootBullet = false;
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;

    public float shootInterval = 12f;
    public float shootDuration = 3f;
    public float bulletFireRate = 0.2f;
    public int bulletDamage = 25;

    private float attackTimer = 0f;
    private float chargeTimer = 0f;

    private bool isPreparingCharge = false;
    private bool isCharging = false;

    private float prepareTimer = 0f;
    private float chargingTimer = 0f;

    private Vector3 chargeDirection;

    private float shootTimer = 0f;
    private float shootingTimer = 0f;
    private float bulletTimer = 0f;
    private bool isShooting = false;

    [Header("Body Separation")]
    [Tooltip("Boss 的世界半徑（capsule radius 1 × scale 2）。玩家不得進入此範圍內。")]
    public float bodyRadius = 2.0f;

    [Header("Attack Effect")]
    public ParticleSystem attackEffect;

    private Rigidbody rb;
    private NavMeshAgent navAgent;
    private NetworkBossController networkBossController;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        navAgent = GetComponent<NavMeshAgent>();
        networkBossController = GetComponent<NetworkBossController>();
    }

    void Start()
    {
        SetupNavAgent();
    }

    void SetupNavAgent()
    {
        if (navAgent == null) return;
        navAgent.speed = moveSpeed;
        navAgent.stoppingDistance = attackDistance;
        navAgent.angularSpeed = 360f;
        navAgent.acceleration = 30f;
        // 正常移動時由 NavMeshAgent 控制位置，Rigidbody 設為 kinematic 避免衝突
        if (rb != null) rb.isKinematic = true;
    }

    void Update()
    {
        if (player == null) return;

        if (canCharge) HandleCharge();
        if (canShootBullet) HandleBulletShoot();
        if (isPreparingCharge || isCharging || isShooting) return;

        NormalMoveAndAttack();
    }

    // 衝刺時在 FixedUpdate 持續施加速度，確保不被摩擦力或碰撞減速
    void LateUpdate()
    {
        if (player == null || isCharging) return;

        Vector3 bossFlat = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 playerFlat = new Vector3(player.position.x, 0f, player.position.z);
        float distance = Vector3.Distance(bossFlat, playerFlat);

        if (distance < bodyRadius)
        {
            Vector3 pushDir = playerFlat - bossFlat;
            if (pushDir == Vector3.zero) pushDir = Vector3.forward;
            else pushDir = pushDir.normalized;

            player.position = new Vector3(
                bossFlat.x + pushDir.x * bodyRadius,
                player.position.y,
                bossFlat.z + pushDir.z * bodyRadius
            );
        }
    }

    void FixedUpdate()
    {
        if (!isCharging || rb == null || rb.isKinematic) return;
        rb.linearVelocity = new Vector3(chargeDirection.x * chargeSpeed, 0f, chargeDirection.z * chargeSpeed);
    }

    void NormalMoveAndAttack()
    {
        Vector3 bossFlat = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 playerFlat = new Vector3(player.position.x, 0f, player.position.z);
        float distance = Vector3.Distance(bossFlat, playerFlat);

        if (navAgent != null && navAgent.enabled)
        {
            if (distance > attackDistance)
            {
                navAgent.isStopped = false;
                navAgent.SetDestination(player.position);
            }
            else
            {
                navAgent.isStopped = true;
                Vector3 lookDir = playerFlat - bossFlat;
                if (lookDir != Vector3.zero) transform.forward = lookDir.normalized;
            }
        }
        else
        {
            // Fallback（無 NavMeshAgent 時）
            if (distance > attackDistance)
            {
                Vector3 move = (playerFlat - bossFlat).normalized;
                transform.Translate(move * moveSpeed * Time.deltaTime, Space.World);
                transform.forward = move;
            }
        }

        if (distance <= attackDistance)
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackCooldown)
            {
                AttackPlayer();
                attackTimer = 0f;
            }
        }
    }

    void HandleCharge()
    {
        if (isShooting) return;

        chargeTimer += Time.deltaTime;

        if (!isPreparingCharge && !isCharging && chargeTimer >= chargeInterval)
        {
            isPreparingCharge = true;
            prepareTimer = 0f;
            chargeTimer = 0f;
            if (navAgent != null && navAgent.enabled) navAgent.isStopped = true;
            Debug.Log("Boss preparing charge!");
        }

        if (isPreparingCharge)
        {
            prepareTimer += Time.deltaTime;

            Vector3 lookDirection = player.position - transform.position;
            lookDirection.y = 0f;
            if (lookDirection != Vector3.zero) transform.forward = lookDirection.normalized;

            if (prepareTimer >= chargePrepareTime)
            {
                chargeDirection = player.position - transform.position;
                chargeDirection.y = 0f;
                chargeDirection = chargeDirection.normalized;

                isPreparingCharge = false;
                isCharging = true;
                chargingTimer = 0f;

                // NavMeshAgent 關閉，切換為 Rigidbody 物理移動
                if (navAgent != null) navAgent.enabled = false;
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.linearVelocity = new Vector3(chargeDirection.x * chargeSpeed, 0f, chargeDirection.z * chargeSpeed);
                }

                Debug.Log("Boss charge!");
            }
        }

        if (isCharging)
        {
            chargingTimer += Time.deltaTime;
            if (chargeDirection != Vector3.zero) transform.forward = chargeDirection;

            // 用距離偵測玩家，不依賴 Trigger（相容 CharacterController）
            Vector3 bossFlat = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 playerFlat = new Vector3(player.position.x, 0f, player.position.z);
            if (Vector3.Distance(bossFlat, playerFlat) < attackDistance)
            {
                NetworkHealth playerHealth = player.GetComponent<NetworkHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(chargeDamage);
                    Debug.Log("Boss charge hit Player!");
                }
                StopCharge();
                return;
            }

            if (chargingTimer >= chargeDuration)
            {
                StopCharge();
                Debug.Log("Boss charge ended!");
            }
        }
    }

    void StopCharge()
    {
        isCharging = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
        if (navAgent != null) navAgent.enabled = true;
    }

    void HandleBulletShoot()
    {
        if (isPreparingCharge || isCharging) return;

        shootTimer += Time.deltaTime;

        if (!isShooting && shootTimer >= shootInterval)
        {
            isShooting = true;
            shootingTimer = 0f;
            bulletTimer = 0f;
            shootTimer = 0f;
            if (navAgent != null && navAgent.enabled) navAgent.isStopped = true;
            Debug.Log("Boss start shooting!");
        }

        if (isShooting)
        {
            shootingTimer += Time.deltaTime;
            bulletTimer += Time.deltaTime;

            Vector3 lookDirection = player.position - transform.position;
            lookDirection.y = 0f;
            if (lookDirection != Vector3.zero) transform.forward = lookDirection.normalized;

            if (bulletTimer >= bulletFireRate)
            {
                ShootBullet();
                bulletTimer = 0f;
            }

            if (shootingTimer >= shootDuration)
            {
                isShooting = false;
                if (navAgent != null && navAgent.enabled) navAgent.isStopped = false;
                Debug.Log("Boss stop shooting!");
            }
        }
    }

    void ShootBullet()
    {
        if (bulletPrefab == null || bulletSpawnPoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        BossBullet bossBullet = bullet.GetComponent<BossBullet>();
        if (bossBullet != null) bossBullet.damage = bulletDamage;
        Mirror.NetworkServer.Spawn(bullet);
    }

    void AttackPlayer()
    {
        if (attackEffect != null) attackEffect.Play();
        networkBossController?.RpcPlayAttackEffect();

        NetworkHealth playerHealth = player.GetComponent<NetworkHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            Debug.Log("Boss attacked Player!");
        }

        GetComponent<BossSound>().PlayAttackSound();
    }

    // 衝刺碰到障礙物：破壞可破壞物件並停止衝刺
    void OnCollisionEnter(Collision collision)
    {
        if (!isCharging) return;

        // 接觸點法線朝上（Y > 0.5）代表地板，忽略
        if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f) return;

        BoxHealth box = collision.gameObject.GetComponent<BoxHealth>();
        if (box != null)
        {
            box.TakeDamage();
            // 可破壞物件：打破後繼續衝刺
            return;
        }

        // 不可破壞物件（固定牆壁等）：停止衝刺
        StopCharge();
        Debug.Log($"Boss charge stopped by: {collision.gameObject.name}");
    }

    public void ApplyDifficulty(BossDifficulty diff, int playerCount = 1)
    {
        difficulty = diff;
        int hp = 100;

        if (difficulty == BossDifficulty.Easy)
        {
            moveSpeed = 4f;
            damage = 30;
            attackDistance = 3f;
            attackCooldown = 1.8f;
            hp = 1500;

            canCharge = false;
            canShootBullet = false;
        }
        else if (difficulty == BossDifficulty.Normal)
        {
            moveSpeed = 4.5f;
            damage = 50;
            attackDistance = 3f;
            attackCooldown = 1.5f;
            hp = 2000;

            canCharge = true;
            chargeInterval = 10f;
            chargePrepareTime = 2f;
            chargeSpeed = 15f;
            chargeDuration = 2f;
            chargeDamage = 80;

            canShootBullet = false;
        }
        else if (difficulty == BossDifficulty.Hard)
        {
            moveSpeed = 5f;
            damage = 80;
            attackDistance = 3f;
            attackCooldown = 1.2f;
            hp = 2500;

            canCharge = true;
            chargeInterval = 10f;
            chargePrepareTime = 1.2f;
            chargeSpeed = 20f;
            chargeDuration = 2.5f;
            chargeDamage = 100;

            canShootBullet = true;
            shootInterval = 12f;
            shootDuration = 3f;
            bulletFireRate = 0.2f;
            bulletDamage = 40;
        }

        int scaledHp = Mathf.RoundToInt(hp * (0.7f + 0.3f * playerCount));
        NetworkHealth health = GetComponent<NetworkHealth>();
        if (health != null)
        {
            health.maxHP = scaledHp;
            health.currentHP = scaledHp;
        }
    }
}
