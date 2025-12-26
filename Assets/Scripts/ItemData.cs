using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public int itemId;
    public string itemName;
    public Sprite icon;
    public int maxStackSize = 99;
    public int sellPrice;

    [TextArea(3, 10)]
    public string description;
}
