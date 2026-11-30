using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    public Dictionary<string, int> items = new Dictionary<string, int>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddItem(string itemName, int amount)
    {
        if (items.ContainsKey(itemName))
        {
            items[itemName] += amount;
        }
        else
        {
            items[itemName] = amount;
        }
        Debug.Log($"[Inventory] ได้รับ {itemName} x{amount} (ในกระเป๋ามี: {items[itemName]})");
    }

    public bool RemoveItem(string itemName, int amount)
    {
        if (!HasItem(itemName, amount)) return false;

        items[itemName] -= amount;
        if (items[itemName] <= 0)
        {
            items.Remove(itemName);
        }
        return true;
    }

    public bool HasItem(string itemName, int amount)
    {
        return items.ContainsKey(itemName) && items[itemName] >= amount;
    }
}