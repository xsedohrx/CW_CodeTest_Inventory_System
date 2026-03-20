using NUnit.Framework.Interfaces;
using System;
using UnityEngine;
using UnityEngine.Events;

public class Item : MonoBehaviour
{
    [SerializeField] private Item_SO itemData;

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Player Tag Match! Triggering Event..."); // <--- ADD THIS
            GameEvents.OnItemCollected?.Invoke(itemData, itemData.amount);
            gameObject.SetActive(false);
        }
    }

}
