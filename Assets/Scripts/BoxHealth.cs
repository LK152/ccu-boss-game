using Mirror;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class BoxHealth : NetworkBehaviour
{
    public GameObject[] itemPrefabs;
    public float respawnTime = 30f;

    private Renderer[] renderers;
    private Collider[] colliders;
    private NavMeshObstacle[] navObstacles;

    public AudioClip breakSound;
    private AudioSource audioSource;

    [SyncVar(hook = nameof(OnBrokenChanged))]
    private bool isBroken;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
        navObstacles = GetComponentsInChildren<NavMeshObstacle>();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void OnBrokenChanged(bool _, bool newVal)
    {
        SetVisible(!newVal);
        if (newVal && breakSound != null)
            audioSource.PlayOneShot(breakSound, AudioManager.GetSFXVolume());
    }

    public void TakeDamage()
    {
        if (!isServer || isBroken) return;
        isBroken = true;
        SpawnItem();
        StartCoroutine(Respawn());
    }

    void SpawnItem()
    {
        if (itemPrefabs.Length == 0) return;
        int index = Random.Range(0, itemPrefabs.Length);
        GameObject item = Instantiate(itemPrefabs[index], transform.position + Vector3.up * 0.5f, Quaternion.identity);
        NetworkServer.Spawn(item);
    }

    void SetVisible(bool visible)
    {
        foreach (var r in renderers) r.enabled = visible;
        foreach (var c in colliders) c.enabled = visible;
        foreach (var n in navObstacles) n.enabled = visible;
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);
        isBroken = false;
    }
}
