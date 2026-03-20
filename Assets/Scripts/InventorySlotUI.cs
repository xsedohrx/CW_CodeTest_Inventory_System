using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text countText;

    public void UpdateSlot(Item_SO item, int count)
    {
        if (item == null)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
            countText.text = "";
        }
        else
        {
            iconImage.enabled = true;
            iconImage.sprite = item.itemIcon; 

            // Only show text if stack is greater than 1 (standard inventory behavior)
            countText.text = count > 1 ? count.ToString() : "";
        }
    }
}
