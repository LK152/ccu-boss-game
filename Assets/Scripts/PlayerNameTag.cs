using UnityEngine;
using TMPro;

public class PlayerNameTag : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 2.4f, 0);
    public TextMeshPro nameText;

    private PlayerName playerName;

    void Start()
    {
        playerName = target.GetComponent<PlayerName>();

        if (playerName != null)
        {
            nameText.text = playerName.playerName;
        }
    }

    void LateUpdate()
    {
        if (target == null || Camera.main == null) return;

        bool active = target.gameObject.activeInHierarchy;
        if (nameText.gameObject.activeSelf != active)
            nameText.gameObject.SetActive(active);

        if (!active) return;

        transform.position = target.position + offset;
        transform.rotation = Camera.main.transform.rotation;

        if (playerName != null)
            nameText.text = playerName.playerName;
    }
}