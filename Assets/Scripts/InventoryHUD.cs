using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryHUD : MonoBehaviour
{
    [Header("Equipped Display (Weapon Slot)")]
    public GameObject weaponSlotGroup;
    public Image weaponIcon;
    public TextMeshProUGUI weaponTierText;

    [Header("Inventory Window (Toggle with 'I')")]
    public GameObject inventoryPanel;

    [Header("Item Slots")]
    public ItemSlotUI copperSlot;
    public ItemSlotUI fiberSlot;
    public ItemSlotUI lekSlot;

    
    [Header("Player Reference")]
    public PlayerController player;

    [Serializable]
    public class ItemSlotUI
    {
        public GameObject slotRoot;
        public Image itemIcon;
        public TextMeshProUGUI amountText;
    }

    private void Start()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false); // ซ่อนกระเป๋าตอนเริ่มเกม
        }
    }

    private void Update()
    {
        // กด 'I' เพื่อเปิด/ปิดหน้าต่างกระเป๋า
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }

        UpdateEquippedDisplay();
        UpdateInventorySlots();
    }

    public void ToggleInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
    }

    private void UpdateEquippedDisplay()
    {
        if (player == null) return;

        if (player.equippedTool != null)
        {
            if (weaponSlotGroup != null) weaponSlotGroup.SetActive(true);

            if (weaponIcon != null)
            {
                weaponIcon.enabled = true;
                weaponIcon.sprite = player.equippedTool.toolSprite;
            }

            if (weaponTierText != null)
            {
                weaponTierText.text = $"Tier {player.equippedTool.tierLevel}";
            }
        }
        else
        {
            if (weaponIcon != null) weaponIcon.enabled = false;
            if (weaponTierText != null) weaponTierText.text = "";
        }
    }

    private void UpdateInventorySlots()
    {
        // ถ้าปิดกระเป๋าอยู่ ไม่ต้องประมวลผลเพื่อประหยัดทรัพยากร
        if (inventoryPanel != null && !inventoryPanel.activeSelf) return;

        int copperCount = 0;
        int fiberCount = 0;
        int lekCount = 0;
        if (Inventory.Instance != null && Inventory.Instance.items != null)
        {
            Inventory.Instance.items.TryGetValue("CopperOre", out copperCount);
            Inventory.Instance.items.TryGetValue("PlantFiber", out fiberCount);
            Inventory.Instance.items.TryGetValue("LekNamphi", out lekCount);
        }

        UpdateSingleSlot(copperSlot, copperCount);
        UpdateSingleSlot(fiberSlot, fiberCount);
        UpdateSingleSlot(lekSlot, lekCount);
    }

    private void UpdateSingleSlot(ItemSlotUI slot, int count)
    {
        if (slot == null || slot.amountText == null) return;

        slot.amountText.text = count.ToString();

        // ปรับความโปร่งใสของไอคอน: ถ้ามีของ ให้แสดงชัดเจน (1f) ถ้าไม่มีของ ให้จางลง (0.3f)
        if (slot.itemIcon != null)
        {
            Color iconColor = slot.itemIcon.color;
            iconColor.a = count > 0 ? 1f : 0.35f;
            slot.itemIcon.color = iconColor;
        }
    }
}