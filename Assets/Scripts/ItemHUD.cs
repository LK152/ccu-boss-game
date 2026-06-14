using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemHUD : MonoBehaviour
{
    [Serializable]
    public struct ItemData
    {
        public ItemType itemType;
        public Sprite icon;
        public string displayName;
        [TextArea] public string description;
    }

    [Header("References")]
    public PlayerInventory playerInventory;
    public GameObject panel;
    public Image itemIcon;
    public TMP_Text itemNameText;
    public TMP_Text itemDescText;

    [Header("Item Data")]
    public ItemData[] items;

    private ItemType? lastItem = null;

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        ItemType? current = playerInventory?.HeldItem;

        if (current == lastItem) return;
        lastItem = current;

        if (!current.HasValue)
        {
            panel.SetActive(false);
            return;
        }

        panel.SetActive(true);

        foreach (var data in items)
        {
            if (data.itemType == current.Value)
            {
                itemIcon.sprite = data.icon;
                itemIcon.enabled = data.icon != null;
                itemNameText.text = data.displayName;
                itemDescText.text = data.description;
                return;
            }
        }
    }
}
