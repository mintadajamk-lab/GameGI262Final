using UnityEngine;

[CreateAssetMenu(fileName = "NewPickaxe", menuName = "Abyss/Tools/Pickaxe")]
public class PickaxeItem : ToolItem
{
    private void OnEnable()
    {
        toolType = ItemType.Pickaxe;
    }
}