using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CraftingUI : MonoBehaviour
{
    [Header("System References")]
    public CraftManager craftManager;
    public PlayerController player;
    public Inventory inventory;
    public GameObject craftUIPanel;

    [Header("UI Display")]
    public TextMeshProUGUI successRateText;
    public TextMeshProUGUI copperReqText;
    public TextMeshProUGUI fiberReqText;
    public TextMeshProUGUI notificationText;
    public Button craftButton;
    public Button upgradeButton;

    [Header("Recipe Settings (LekNamphi)")]
    public int reqCopper = 2;
    public int reqFiber = 3;
    [Range(0, 100)] public float successRate = 80f; // เปอร์เซ็นต์คราฟต์สำเร็จ (ปรับใน Inspector ได้)

    [Header("Upgrade Settings")]
    [Range(0, 100)] public float upgradeSuccessRate = 60f; // เปอร์เซ็นต์อัปเกรดสำเร็จ (ถ้าพลาดจะลด Tier)

    private void Update()
    {
        if (craftUIPanel != null && craftUIPanel.activeSelf)
        {
            RefreshUI();
        }
    }

    public void RefreshUI()
    {
        int currentCopper = GetItemCount("CopperOre");
        int currentFiber  = GetItemCount("PlantFiber");

        if (successRateText != null)
            successRateText.text = $"Success {successRate}%";

        string copperColor = (currentCopper >= reqCopper) ? "white" : "red";
        string fiberColor  = (currentFiber >= reqFiber)   ? "white" : "red";

        if (copperReqText != null)
            copperReqText.text = $"<color={copperColor}>{currentCopper}</color>/{reqCopper}";
        
        if (fiberReqText != null)
            fiberReqText.text  = $"<color={fiberColor}>{currentFiber}</color>/{reqFiber}";

        if (craftButton != null)
            craftButton.interactable = (currentCopper >= reqCopper && currentFiber >= reqFiber);
    }

    // --- ปุ่มคราฟต์ LekNamphi (ถ้าแตก ของหาย) ---
    public void Btn_CraftHardBlade()
    {
        int currentCopper = GetItemCount("CopperOre");
        int currentFiber  = GetItemCount("PlantFiber");

        if (currentCopper < reqCopper || currentFiber < reqFiber)
        {
            ShowNotification("Not enough materials!", Color.red);
            return;
        }

        // หักวัตถุดิบออกจากกระเป๋าทันทีที่กดเริ่มคราฟต์
        Inventory.Instance.RemoveItem("CopperOre", reqCopper);
        Inventory.Instance.RemoveItem("PlantFiber", reqFiber);

        float roll = Random.Range(0f, 100f);
        if (roll <= successRate)
        {
            // คราฟต์สำเร็จ: ได้รับไอเทม
            Inventory.Instance.AddItem("LekNamphi", 1);
            ShowNotification("Craft Success! Received: LekNamphi", Color.green);
        }
        else
        {
            // คราฟต์แตก: เสียของฟรี
            ShowNotification("Craft Failed! Materials Lost...", Color.red);
        }

        RefreshUI();
    }

    // --- ปุ่มอัปเกรดอาวุธ (ถ้าพลาด ของหาย + ลดระดับ Tier) ---
    public void Btn_UpgradeTool()
    {
        if (player == null || player.equippedTool == null) return;

        ToolItem tool = player.equippedTool;

        // ==========================================
        // 1. อีเตอร์ (Pickaxe): LekNamphi x2 + CopperOre x2
        // ==========================================
        if (tool.toolType == ItemType.Pickaxe)
        {
            int reqLek = 2;
            int reqCopper = 2;

            if (GetItemCount("LekNamphi") >= reqLek && GetItemCount("CopperOre") >= reqCopper)
            {
                // หักวัตถุดิบทันที
                Inventory.Instance.RemoveItem("LekNamphi", reqLek);
                Inventory.Instance.RemoveItem("CopperOre", reqCopper);

                // สุ่มอัตราตีบวก
                float roll = Random.Range(0f, 100f);
                if (roll <= upgradeSuccessRate)
                {
                    tool.Upgrade();
                    ShowNotification($"Success! Pickaxe upgraded to Tier {tool.tierLevel}", Color.green);
                }
                else
                {
                    tool.Downgrade();
                    ShowNotification($"Failed! Pickaxe downgraded to Tier {tool.tierLevel}", Color.red);
                }

                player.UpdateToolDisplay();
            }
            else
            {
                ShowNotification("Not enough materials for Pickaxe upgrade!", Color.red);
            }
        }
        // ==========================================
        // 2. ดาบ (Sword): LekNamphi x2 + PlantFiber x2
        // ==========================================
        else if (tool.toolType == ItemType.Sword)
        {
            int reqLek = 2;
            int reqFiber = 2;

            if (GetItemCount("LekNamphi") >= reqLek && GetItemCount("PlantFiber") >= reqFiber)
            {
                // หักวัตถุดิบทันที
                Inventory.Instance.RemoveItem("LekNamphi", reqLek);
                Inventory.Instance.RemoveItem("PlantFiber", reqFiber);

                // สุ่มอัตราตีบวก
                float roll = Random.Range(0f, 100f);
                if (roll <= upgradeSuccessRate)
                {
                    tool.Upgrade();
                    ShowNotification($"Success! Sword upgraded to Tier {tool.tierLevel}", Color.green);
                }
                else
                {
                    tool.Downgrade();
                    ShowNotification($"Failed! Sword downgraded to Tier {tool.tierLevel}", Color.red);
                }

                player.UpdateToolDisplay();
            }
            else
            {
                ShowNotification("Not enough materials for Sword upgrade!", Color.red);
            }
        }

        RefreshUI();
    }

    public void Btn_CloseUI()
    {
        if (notificationText != null) notificationText.text = "";
        if (craftUIPanel != null) craftUIPanel.SetActive(false);
    }

    private void ShowNotification(string message, Color textColor)
    {
        if (notificationText != null)
        {
            notificationText.text = message;
            notificationText.color = textColor;
        }
    }

    private int GetItemCount(string itemName)
    {
        if (Inventory.Instance != null && Inventory.Instance.items.ContainsKey(itemName))
        {
            return Inventory.Instance.items[itemName];
        }
        return 0;
    }
}