using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NetworkPlayerSetup : NetworkBehaviour
{
    [Header("Input — disabled on remote players")]
    [SerializeField] private MonoBehaviour[] inputComponents;

    [Header("Camera")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private AudioListener audioListener;
    [SerializeField] private CameraFollow cameraFollow;

    [Header("HUD")]
    [SerializeField] private HealthBarUI healthBarUI;
    [SerializeField] private TextMeshProUGUI nameText;

    [SyncVar(hook = nameof(OnNameChanged))]
    public string playerDisplayName;

    private Transform bossTransform;
    private float bossBodyRadius;

    private void OnNameChanged(string _, string newName)
    {
        if (nameText != null) nameText.text = newName;
    }

    public override void OnStartClient()
    {
        if (healthBarUI != null)
            healthBarUI.target = GetComponent<NetworkHealth>();

        if (!isLocalPlayer)
        {
            foreach (MonoBehaviour comp in inputComponents)
                if (comp != null) comp.enabled = false;
            if (playerCamera != null) playerCamera.enabled = false;
            if (audioListener != null) audioListener.enabled = false;
            return;
        }

        if (cameraFollow != null)
            cameraFollow.target = transform;

        ItemHUD itemHUD = FindObjectOfType<ItemHUD>();
        if (itemHUD != null)
            itemHUD.playerInventory = GetComponent<PlayerInventory>();
    }

    private void LateUpdate()
    {
        if (!isLocalPlayer) return;

        if (bossTransform != null && !bossTransform.gameObject.activeInHierarchy)
            bossTransform = null;

        if (bossTransform == null)
        {
            GameObject boss = GameObject.FindWithTag("Boss");
            if (boss == null) return;
            bossTransform = boss.transform;
            CapsuleCollider capsule = boss.GetComponentInChildren<CapsuleCollider>();
            bossBodyRadius = capsule != null
                ? capsule.radius * Mathf.Max(bossTransform.lossyScale.x, bossTransform.lossyScale.z)
                : 2f;
        }

        Vector3 bossFlat = new Vector3(bossTransform.position.x, 0f, bossTransform.position.z);
        Vector3 playerFlat = new Vector3(transform.position.x, 0f, transform.position.z);
        float distance = Vector3.Distance(bossFlat, playerFlat);

        if (distance < bossBodyRadius)
        {
            Vector3 pushDir = (playerFlat - bossFlat);
            if (pushDir == Vector3.zero) pushDir = Vector3.forward;
            else pushDir = pushDir.normalized;

            transform.position = new Vector3(
                bossFlat.x + pushDir.x * bossBodyRadius,
                transform.position.y,
                bossFlat.z + pushDir.z * bossBodyRadius
            );
        }
    }

    public void SwitchCameraToBoss()
    {
        if (!isLocalPlayer) return;

        GameObject boss = GameObject.FindWithTag("Boss");
        if (cameraFollow != null && boss != null)
            cameraFollow.target = boss.transform;

        if (cameraFollow != null)
            cameraFollow.transform.SetParent(null);

        ShowDeathOverlay();
    }

    private void ShowDeathOverlay()
    {
        GameObject canvasGO = new GameObject("DeathOverlay");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasGO.AddComponent<CanvasScaler>();

        GameObject panelGO = new GameObject("Panel");
        panelGO.transform.SetParent(canvasGO.transform, false);
        Image panel = panelGO.AddComponent<Image>();
        panel.color = new Color(0.1f, 0.1f, 0.1f, 0.55f);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.sizeDelta = Vector2.zero;

        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(panelGO.transform, false);
        TextMeshProUGUI text = textGO.AddComponent<TextMeshProUGUI>();
        text.text = "You Died";
        text.fontSize = 72;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(0.85f, 0.15f, 0.15f, 1f);
        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0f, 0.45f);
        textRect.anchorMax = new Vector2(1f, 0.6f);
        textRect.sizeDelta = Vector2.zero;
    }

    [Command]
    public void CmdDestroyItem(NetworkIdentity item)
    {
        if (item != null) NetworkServer.Destroy(item.gameObject);
    }

    [Command]
    public void CmdApplyDamage(NetworkIdentity target, int damage)
    {
        if (target == null) return;
        NetworkHealth health = target.GetComponent<NetworkHealth>();
        if (health != null) { health.TakeDamage(damage); return; }
        BoxHealth box = target.GetComponent<BoxHealth>();
        if (box != null) box.TakeDamage();
    }
}
