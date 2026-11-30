using UnityEngine;

public abstract class ToolItem : ScriptableObject
{
    public string toolName;
    public ItemType toolType;
    public int tierLevel = 1;
    public int efficiency = 1;
    public Sprite toolSprite;
    public float spriteRotationOffset = -90f;
    [Header("Visuals per Tier")]
    public Sprite[] tierSprites; // ช่อง 0 = Tier 1, ช่อง 1 = Tier 2, ช่อง 2 = Tier 3...
    // ฟังก์ชันรีเซ็ตค่ากลับเป็นค่าเริ่มต้นเมื่อเริ่มเกมใหม่
    public virtual void ResetToDefault()
    {
        tierLevel = 1;
        efficiency = 1;
        UpdateSpriteByTier(1);
    }
    // เรียกใช้ฟังก์ชันนี้ทุกครั้งที่ Tier เปลี่ยน
    public void UpdateSpriteByTier(int currentTier)
    {
        if (tierSprites != null && tierSprites.Length > 0)
        {
            // แปลง Tier (เริ่มที่ 1) ให้เป็น Index (เริ่มที่ 0) และกันไม่ให้เกินจำนวนรูปที่มี
            int index = Mathf.Clamp(currentTier - 1, 0, tierSprites.Length - 1);
            toolSprite = tierSprites[index];
        }
    }

    public virtual void Upgrade()
    {
        tierLevel++;
        efficiency += 2;
        UpdateSpriteByTier(tierLevel); // <--- เพิ่มบรรทัดนี้
        Debug.Log($"[Upgrade] {toolName} อัปเกรดเป็น Tier {tierLevel} สำเร็จ! (Efficiency: {efficiency})");
    }
    public virtual void Downgrade()
    {
        if (tierLevel > 1)
        {
            tierLevel--;
            efficiency = Mathf.Max(1, efficiency - 2); // ลดพลังลง 2 หน่วย และไม่ให้ต่ำกว่า 1
            UpdateSpriteByTier(tierLevel);
            Debug.Log($"[Downgrade] {toolName} ลดระดับเหลือ Tier {tierLevel}! (Efficiency: {efficiency})");
        }
        else
        {
            Debug.Log($"[Downgrade] {toolName} อยู่ที่ Tier 1 อยู่แล้ว ไม่สามารถลดระดับลงได้อีก");
        }
    }
}