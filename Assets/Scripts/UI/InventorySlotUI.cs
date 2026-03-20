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
        if (inv.slots[slotIndex].IsEmpty)
        {
            eventData.pointerDrag = null; // Cancels the drag immediately
            return;
        }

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
        InventorySlotUI sourceUI = eventData.pointerDrag.GetComponent<InventorySlotUI>();
        if (sourceUI != null)
        {
            inv.SwapSlots(sourceUI.slotIndex, this.slotIndex);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (canvasGroup != null) canvasGroup.blocksRaycasts = true;

        transform.SetParent(originalParent);
        transform.localPosition = Vector3.zero;

        // Check if the mouse is currently over ANY UI element
        // If it's NOT over a UI element, then the user dropped it in the "World"
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (!inv.slots[slotIndex].IsEmpty)
            {
                inv.DropItem(slotIndex);
            }
        }

        inv.RefreshUI();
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
