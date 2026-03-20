using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/Item")]
public class Item_SO : ScriptableObject
{
    public string itemName;
    public string itemType;
    public int maxStackSize = 64;
    public int amount;
    public Sprite itemIcon;
    public GameObject itemPrefab;
    
    //todo refactor to work with the grid x/y
    public int itemSize;
    
    
}
