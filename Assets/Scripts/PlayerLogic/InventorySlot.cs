using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public Item_SO item;
    public int count;

    public bool IsEmpty => item == null;
    public bool IsFull => item != null && count >= item.maxStackSize;

    public void ClearSlot() {
        item = null;
        count = 0;
    }

}
