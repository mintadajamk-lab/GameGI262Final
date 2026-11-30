using UnityEngine;

public class CraftingStation : MonoBehaviour
{
    public GameObject craftUIPanel; // หน้าต่าง UI ที่จะให้เปิด/ปิด

    public void Interact()
    {
        // สลับเปิด/ปิด หน้าต่างเมนูคราฟต์
        bool isActive = craftUIPanel.activeSelf;
        craftUIPanel.SetActive(!isActive);
    }
}