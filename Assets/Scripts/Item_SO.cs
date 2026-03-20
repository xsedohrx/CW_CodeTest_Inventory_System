using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/Item")]
public class Item_SO : ScriptableObject
{
    public string itemName;
    public string itemType;
    public int maxStackSize = 64;
    public int amount = 1;
    public Sprite itemIcon;
    public GameObject itemPrefab;

    [Header("Grid Settings (Optional)")]
    public Vector2Int itemSize = new Vector2Int(1, 1);


}
