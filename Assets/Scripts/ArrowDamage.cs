using Mirror;
using UnityEngine;

public class ArrowDamage : NetworkBehaviour
{
    public int damage = 220;
    public float lifeTime = 5f;
    [SyncVar] public float speed = 20f;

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

        if (other.CompareTag("Boss"))
            other.GetComponent<NetworkHealth>()?.TakeDamage(damage);
        else if (other.CompareTag("Player"))
            return;
        else if (other.CompareTag("Box"))
            other.GetComponent<BoxHealth>()?.TakeDamage();

        NetworkServer.Destroy(gameObject);
    }
}
