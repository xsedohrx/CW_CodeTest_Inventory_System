using UnityEngine;

public class Input_Manager : MonoBehaviour
{
    [SerializeField] private UI_Manager manager;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I)){
            manager.ToggleInventory();
        }
    }
}
