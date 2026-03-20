using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/Item")]
public class Item_SO : ScriptableObject
{
    public string itemName;
    public string itemType;
    public int amount;
    public Texture2D itemImage;
    public Texture2D itemTexture;
    public GameObject itemPrefab;
    
    //todo refactor to work with the grid x/y
    public int itemSize;
    
    
}
