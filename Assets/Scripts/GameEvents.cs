using NUnit.Framework.Interfaces;
using UnityEngine;
using UnityEngine.Events;

public class GameEvents : MonoBehaviour
{
    public static UnityAction<Item_SO, int> OnItemCollected;

    public static void TriggerItemCollected(Item_SO item, int amount)
    {
        OnItemCollected?.Invoke(item, amount);
    }
}
