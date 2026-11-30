using UnityEngine;

[CreateAssetMenu(fileName = "NewSword", menuName = "Abyss/Tools/Sword")]
public class SwordItem : ToolItem
{
    private void OnEnable()
    {
        toolType = ItemType.Sword;
    }
}