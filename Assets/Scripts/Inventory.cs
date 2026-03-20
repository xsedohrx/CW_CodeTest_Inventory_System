using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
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
        
    }
}
