using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("Settings")]
    public int width = 4;
    public int height = 5;

    [Header("UI References")]
    public GameObject slotPrefab;
    public Transform gridParent;

    public InventorySlot[] slots;
    private InventorySlotUI[] uiSlots;

    public void Awake()
    {
        slots = new InventorySlot[width * height];
        for(int i = 0; i < slots.Length; i++)
        {
            slots[i] = new InventorySlot();
            
        }
        SetupUI(); 
    }

    private void SetupUI()
    {
        uiSlots = new InventorySlotUI[slots.Length];

        for (int i = 0;i < uiSlots.Length; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, gridParent);
            uiSlots[i] = slotObj.GetComponent<InventorySlotUI>();

            uiSlots[i].Init(i, this);
        }
    }

    public void OnEnable()
    {
        GameEvents.OnItemCollected += HandleItemAdded;
    }

    public void OnDisable()
    {
        GameEvents.OnItemCollected -= HandleItemAdded;
    }

    private void HandleItemAdded(Item_SO data, int amount)
    {
        Debug.Log($"Inventory received: {amount}x, {data.name}");
        AddItemToGrid(data, amount);

    }

    private void AddItemToGrid(Item_SO data, int amount)
    {
        int remaining = amount;

        //Try to add to existing stacks first
        foreach (var slot in slots)
        {
            if (slot.item == data && !slot.IsFull)
            {
                int spaceInStack = data.maxStackSize - slot.count;
                int amountToAdd = Mathf.Min(remaining, spaceInStack);

                slot.count += amountToAdd;
                remaining -= amountToAdd;
            }
            if (remaining <= 0) break;
        }

        //If still remaining, find empty slots
        if (remaining > 0)
        {
            foreach (var slot in slots)
            {
                if (slot.IsEmpty)
                {
                    slot.item = data;
                    int amountToAdd = Mathf.Min(remaining, data.maxStackSize);

                    slot.count = amountToAdd;
                    remaining -= amountToAdd;
                }
                if (remaining <= 0) break;
            }
        }

        if (remaining > 0)
        {
            Debug.LogWarning("Inventory Full! Could not add: " + remaining);
        }

        RefreshUI();
    }

    public void RefreshUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {          
            uiSlots[i].UpdateSlot(slots[i].item, slots[i].count);
        }
    }
    public void SwapSlots(int indexA, int indexB)
    {
        InventorySlot temp = slots[indexA];
        slots[indexA] = slots[indexB];
        slots[indexB] = temp;
        RefreshUI();
    }

    public void DropItem(int index)
    {
        InventorySlot slot = slots[index];
        if (slot == null || slot.IsEmpty) return;

        Vector3 spawnPos = transform.position + transform.forward * 1.5f;
        spawnPos.y = 0.5f; // Ensure it's above the floor

        GameObject droppedObj = Instantiate(slot.item.itemPrefab, spawnPos, Quaternion.identity);

        if (droppedObj.TryGetComponent(out Item worldItem))
        {
            //TODO worldItem.itemData = slot.item; (Assign the SO back to the script)
        }

        slot.ClearSlot();
        RefreshUI();
    }
}
