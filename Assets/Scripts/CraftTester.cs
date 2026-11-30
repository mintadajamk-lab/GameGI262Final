using System.Collections.Generic;
using UnityEngine;

public class CraftTester : MonoBehaviour
{
    public CraftManager craftManager;
    public PlayerController player;

    private void Update()
    {
        // 1. กดปุ่ม C: ผสมของเพื่อสร้าง LekNamphi (ใช้ CopperOre 3 + PlantFiber 3)
        if (Input.GetKeyDown(KeyCode.C))
        {
            var testMaterials = new Dictionary<string, int>
            {
                { "CopperOre", 3 },
                { "PlantFiber", 3 }
            };

            Debug.Log("[Tester] กำลังลองผสมวัตถุดิบ...");
            craftManager.TryExperimentCraft(testMaterials);
        }

        // 2. กดปุ่ม U: อัปเกรดอุปกรณ์ "ชิ้นที่กำลังถืออยู่"
        if (Input.GetKeyDown(KeyCode.U))
        {
            if (player.equippedTool == null)
            {
                Debug.Log("[Tester] ไม่ได้ถืออุปกรณ์อะไรอยู่เลย!");
                return;
            }

            // แยกประเภทการอัปเกรดตามชนิดอาวุธที่ถือ
            if (player.equippedTool.toolType == ItemType.Pickaxe)
            {
                Debug.Log($"[Tester] พยายามอัปเกรด {player.equippedTool.toolName}...");
                // ที่ขุดแร่: ใช้ CopperOre 2 ก้อนในการตีบวก
                craftManager.UpgradeTool(player.equippedTool, "CopperOre", 2);
            }
            else if (player.equippedTool.toolType == ItemType.Sword)
            {
                Debug.Log($"[Tester] พยายามอัปเกรด {player.equippedTool.toolName}...");
                // ดาบ: ใช้ LekNamphi 1 ชิ้นในการตีบวก
                craftManager.UpgradeTool(player.equippedTool, "LekNamphi", 1);
            }
        }
    }
}