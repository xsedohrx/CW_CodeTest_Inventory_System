using UnityEngine;

public class Item_Spawner : MonoBehaviour
{
    [SerializeField] private SpawnList_SO itemSpawnList;
    public Camera mainCamera;
    public float spawnPadding = 0.1f;
    public float spawnOffsetToCamera = 15;


    private void Start()
    {
        foreach(Item_SO item in itemSpawnList.items)
        {
            SpawnItemAtRandomLocation();
        }
    }

    private void SpawnItemAtRandomLocation() { 
        float randomX  = Random.Range(spawnPadding, 1f - spawnPadding);
        float randomY  = Random.Range(spawnPadding, 1f - spawnPadding);
        float distanceToFloor = mainCamera.transform.position.y;

        Vector3 viewportPoint = new Vector3(randomX, randomY, distanceToFloor);
        Vector3 spawnWorldPos = mainCamera.ViewportToWorldPoint(viewportPoint + new Vector3(0, 0, spawnOffsetToCamera));

        spawnWorldPos.y = 0;

        Instantiate(itemSpawnList.items[0].itemPrefab, spawnWorldPos, Quaternion.identity);

    }   


}
