using Mirror;
using UnityEngine;

public class BossBullet : NetworkBehaviour
{
    public float speed = 15f;
    public int damage = 25;
    public float lifeTime = 5f;

    public override void OnStartServer()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isServer) return;

        if (other.CompareTag("Player"))
        {
            other.GetComponent<NetworkHealth>()?.TakeDamage(damage);
            NetworkServer.Destroy(gameObject);
        }
        else if (!other.CompareTag("Boss"))
        {
            NetworkServer.Destroy(gameObject);
        }
    }
}
