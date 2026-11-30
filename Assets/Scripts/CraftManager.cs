using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class HiddenRecipe
{
    public string resultItem;
    public int resultAmount = 1;
    public List<IngredientData> ingredients = new List<IngredientData>();

    [Serializable]
    public struct IngredientData
    {
        public string itemName;
        public int amount;
    }

    public bool IsMatch(Dictionary<string, int> inputMaterials)
    {
        if (inputMaterials.Count != ingredients.Count) return false;

        foreach (var req in ingredients)
        {
            if (!inputMaterials.ContainsKey(req.itemName) || inputMaterials[req.itemName] != req.amount)
            {
                return false;
            }
        }
        return true;
    }
}

public class CraftManager : MonoBehaviour
{
    public List<HiddenRecipe> secretRecipes = new List<HiddenRecipe>();

    // 1. ระบบคราฟต์ไอเทม
    public bool TryExperimentCraft(Dictionary<string, int> inputMaterials)
    {
        // เช็คว่ามีของในตัวครบตามที่ส่งมาไหม
        foreach (var pair in inputMaterials)
        {
            if (!Inventory.Instance.HasItem(pair.Key, pair.Value))
            {
                Debug.Log($"[Craft] วัตถุดิบในกระเป๋าไม่พอ: {pair.Key}");
                return false;
            }
        }

        // วนลูปตรวจสูตร
        foreach (var recipe in secretRecipes)
        {
            if (recipe.IsMatch(inputMaterials))
            {
                // หักของทั้งหมดที่ใช้
                foreach (var pair in inputMaterials)
                {
                    Inventory.Instance.RemoveItem(pair.Key, pair.Value);
                }

                // มอบไอเทมผลลัพธ์
                Inventory.Instance.AddItem(recipe.resultItem, recipe.resultAmount);
                Debug.Log($"[Craft] ผสมสำเร็จ! ค้นพบสูตร: {recipe.resultItem} x{recipe.resultAmount}");
                return true;
            }
        }

        Debug.Log("[Craft] ส่วนผสมไม่ถูกต้อง ไม่เกิดอะไรขึ้น");
        return false;
    }

    // 2. ระบบอัปเกรดอาวุธแบบวัตถุดิบเดี่ยว (ของเดิม)
    public bool UpgradeTool(ToolItem tool, string oreRequired, int requiredAmount)
    {
        if (tool == null) return false;

        if (Inventory.Instance.HasItem(oreRequired, requiredAmount))
        {
            Inventory.Instance.RemoveItem(oreRequired, requiredAmount);
            tool.Upgrade();
            return true;
        }

        Debug.Log($"[Upgrade] แร่ไม่พอ ต้องการ {oreRequired} x{requiredAmount}");
        return false;
    }

    // 3. ระบบอัปเกรดอาวุธแบบ 2 วัตถุดิบ (เพิ่มใหม่)
    public bool UpgradeToolDouble(ToolItem tool, string mat1, int amount1, string mat2, int amount2)
    {
        if (tool == null) return false;

        if (Inventory.Instance.HasItem(mat1, amount1) && Inventory.Instance.HasItem(mat2, amount2))
        {
            Inventory.Instance.RemoveItem(mat1, amount1);
            Inventory.Instance.RemoveItem(mat2, amount2);
            tool.Upgrade();
            return true;
        }

        Debug.Log($"[Upgrade] วัตถุดิบไม่พอ ต้องการ {mat1} x{amount1} และ {mat2} x{amount2}");
        return false;
    }
}