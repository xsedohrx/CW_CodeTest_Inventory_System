using NUnit.Framework.Interfaces;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Item : MonoBehaviour
{


    public Item_SO itemData;

    private void Start()
    {
        if (itemData != null)
            GetComponent<SpriteRenderer>().sprite = itemData.itemIcon;
    }


    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            Debug.Log("Player Tag Match! Triggering Event...");
            GameEvents.OnItemCollected?.Invoke(itemData, itemData.amount);
            gameObject.SetActive(false);
        }
    }

}
