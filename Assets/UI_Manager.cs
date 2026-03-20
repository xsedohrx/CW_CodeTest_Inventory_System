using UnityEngine;

public class UI_Manager : MonoBehaviour
{
    [SerializeField] private GameObject inventoryUI;

    private void Start()
    {
        inventoryUI.SetActive(false);
    }

    public void ToggleInventory()
    {
        inventoryUI.SetActive(!inventoryUI.activeSelf);
    }

}
