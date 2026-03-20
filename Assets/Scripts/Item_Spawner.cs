using UnityEngine;

public class Item_Spawner : MonoBehaviour 
{
    [SerializeField] private SpawnList_SO itemSpawnList;
    private Camera mainCamera;
    [SerializeField] int spawnTimes = 10;
    public float spawnPadding = 0.1f;
    public float spawnOffsetToCamera = 15;


    private void Start()
    {
        mainCamera = Camera.main;
        // Safety check to ensure the list isn't empty
        if (itemSpawnList == null || itemSpawnList.items.Count == 0)
        {
            Debug.LogError("Spawn List is empty or missing!");
            return;
        }

        for (int i = 0; i < spawnTimes; i++)
        {
            int randomIndex = Random.Range(0, itemSpawnList.items.Count);
            SpawnItemAtRandomLocation(randomIndex);
        }
    }

    private void SpawnItemAtRandomLocation(int spawnIndex) { 
        float randomX  = Random.Range(spawnPadding, 1f - spawnPadding);
        float randomY  = Random.Range(spawnPadding, 1f - spawnPadding);
        float distanceToFloor = mainCamera.transform.position.y;

        Vector3 viewportPoint = new Vector3(randomX, randomY, distanceToFloor);
        Vector3 spawnWorldPos = mainCamera.ViewportToWorldPoint(viewportPoint + new Vector3(0, 0, spawnOffsetToCamera));
        Instantiate(itemSpawnList.items[spawnIndex].itemPrefab, spawnWorldPos, Quaternion.identity);
    }   
}
