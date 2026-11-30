using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Resource Settings")]
    public GameObject[] nodePrefabs; // ใส่ Prefab ของ Copper_Node และ Vine_Node
    public Transform[] spawnPoints;  // ใส่จุด Point 1, Point 2... ที่มาร์คไว้ในฉาก

    [Header("Spawn Rate")]
    public float respawnCooldown = 3f; // เวลาสุ่มเกิด (วินาที)
    
    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        
        // เมื่อครบเวลาที่กำหนด ให้เรียกฟังก์ชันสุ่มเกิด
        if (timer >= respawnCooldown)
        {
            timer = 0f;
            SpawnRandomNode();
        }
    }

    public void SpawnRandomNode()
{
    // ตรวจสอบความปลอดภัย ป้องกัน Error ถ้ายังไม่ได้ใส่ตั้งค่า
    if (spawnPoints.Length == 0 || nodePrefabs.Length == 0) return;

    // 1. สุ่มจุดเกิด (0 ถึง จำนวน Point ทั้งหมด)
    Transform targetPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

    // 🔴 เพิ่มบรรทัดนี้: เช็คว่าจุดเกิดถูกทำลายไปแล้วหรือยัง (แก้ Error ตอนเปลี่ยนด่าน)
    if (targetPoint == null) 
    {
        return; // ถ้าย้ายด่านแล้วจุดเกิดหายไป ให้ยกเลิกการเสกทันที
    }

    // 2. เช็คว่าจุดนั้นมีทรัพยากรอื่นวางอยู่หรือยัง (รัศมี 0.5)
    Collider2D hit = Physics2D.OverlapCircle(targetPoint.position, 0.5f);
    
    // ถ้าจุดนั้นว่าง (ไม่ชนกับอะไรเลย) ถึงจะยอมให้เสกของขึ้นมา
    if (hit == null)
    {
        GameObject selectedPrefab = nodePrefabs[Random.Range(0, nodePrefabs.Length)];
        Instantiate(selectedPrefab, targetPoint.position, Quaternion.identity);
        Debug.Log($"[Spawner] งอก {selectedPrefab.name} ที่พิกัด {targetPoint.position}");
    }
}
}