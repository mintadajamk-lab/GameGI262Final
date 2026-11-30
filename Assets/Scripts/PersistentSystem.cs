using UnityEngine;

public class PersistentSystem : MonoBehaviour
{
    private static PersistentSystem instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // ห้ามลบทิ้งตอนเปลี่ยนฉาก
        }
        else
        {
            Destroy(gameObject); 
        }
    }
}