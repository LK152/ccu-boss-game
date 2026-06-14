using System.Collections;
using Mirror;
using UnityEngine;

public class NetworkBossController : NetworkBehaviour
{
    private BossAI bossAI;
    [SerializeField] private ParticleSystem attackEffect;

    public override void OnStartServer()
    {
        bossAI = GetComponent<BossAI>();
        int diffIndex = PlayerPrefs.GetInt("SingleMode_Difficulty", 1);
        int playerCount = ((NetworkCharacterSpawner)NetworkManager.singleton).pendingPlayerCount;
        bossAI.ApplyDifficulty((BossAI.BossDifficulty)diffIndex, playerCount);
        StartCoroutine(UpdateNearestPlayer());
    }

    public override void OnStartClient()
    {
        if (isServer) return;
        BossAI ai = GetComponent<BossAI>();
        if (ai != null) ai.enabled = false;
        UnityEngine.AI.NavMeshAgent nav = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (nav != null) nav.enabled = false;
    }

    [ClientRpc]
    public void RpcPlayAttackEffect()
    {
        if (attackEffect != null) attackEffect.Play();
    }

    private IEnumerator UpdateNearestPlayer()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
            float nearest = float.MaxValue;
            Transform nearestTransform = null;

            foreach (GameObject p in players)
            {
                float dist = Vector3.Distance(transform.position, p.transform.position);
                if (dist < nearest)
                {
                    nearest = dist;
                    nearestTransform = p.transform;
                }
            }

            bossAI.player = nearestTransform;
        }
    }
}
