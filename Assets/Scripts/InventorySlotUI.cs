using NUnit;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text countText;

    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private int slotIndex;
    private Inventory inv;

    public void Init(int index, Inventory inventory)
    {
        slotIndex = index;
        inv = inventory;

        // This line finds the component OR adds it if it's missing
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        if (inv.slots[slotIndex].IsEmpty) return;

        originalParent = transform.parent;
        transform.SetParent(transform.root); 
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnDrop(PointerEventData eventData)
    {
        // Get the index of the slot we dragged FROM
        InventorySlotUI sourceUI = eventData.pointerDrag.GetComponent<InventorySlotUI>();
        if (sourceUI != null)
        {
            inv.SwapSlots(sourceUI.slotIndex, this.slotIndex);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        transform.SetParent(originalParent);
        transform.localPosition = Vector3.zero;

        if (eventData.pointerEnter == null || !eventData.pointerEnter.CompareTag("InventorySlot"))
        {
            inv.DropItem(slotIndex);
        }
    }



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
