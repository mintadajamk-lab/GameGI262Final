using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    [Header("Resource Settings")]
    public string resourceName = "CopperOre"; // ชื่อไอเทมที่จะได้รับ
    
    public int dropAmount = 1;                // จำนวนที่ดรอป
    public ItemType effectiveToolType;        // อาวุธที่แพ้ทาง (Pickaxe หรือ Sword)

    [Header("Health Settings")]
    public int maxHealth = 5;                 // เลือดสูงสุดของ Node
    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    // ฟังก์ชันรับการโจมตีจาก ToolItem ของผู้เล่น
    public void OnHit(ToolItem tool)
    {
        if (tool == null) return;

        int finalDamage = 0;

        // ตรวจสอบว่าใช้อาวุธถูกประเภทหรือไม่
        if (tool.toolType == effectiveToolType)
        {
            // ใช้อาวุธถูกประเภท: ทำดาเมจเต็มตามค่า Efficiency ของอาวุธ
            finalDamage = tool.efficiency;
            Debug.Log($"[OnHit] โจมตีตรงประเภท! ทำดาเมจ {finalDamage} ใส่ {gameObject.name}");
        }
        else
        {
            // ใช้อาวุธผิดประเภท (เช่น เอาดาบไปฟันหิน หรือเอาอีเตอร์ไปฟันเถาวัลย์)
            // กำหนดให้ดาเมจเป็น 0 (ฟันไม่เข้า) หรือ 1 (ดาเมจเบามาก)
            finalDamage = 0; 
            Debug.Log($"[OnHit] อาวุธผิดประเภท! ตีไม่เข้า (ต้องการ {effectiveToolType})");
        }

        currentHealth -= finalDamage;
        Debug.Log($"[Node] {gameObject.name} เลือดคงเหลือ: {Mathf.Max(0, currentHealth)}/{maxHealth}");

        // เลือดหมด -> แจกของและทำลายตัวเอง
        if (currentHealth <= 0)
        {
            Harvest();
        }
    }

    private void Harvest()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.AddItem(resourceName, dropAmount);
            Debug.Log($"[Harvest] ได้รับ {resourceName} x{dropAmount}");
        }

        // ลบอ็อบเจกต์ออกจากฉาก (หรือส่งสัญญาณให้ Spawner เริ่มนับเวลาเกิดใหม่)
        Destroy(gameObject);
    }
}