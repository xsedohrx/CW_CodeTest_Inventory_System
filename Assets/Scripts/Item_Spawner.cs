using UnityEngine;

public class Item_Spawner : MonoBehaviour 
{
    [SerializeField] private SpawnList_SO itemSpawnList;
    public Camera mainCamera;
    public float spawnPadding = 0.1f;
    public float spawnOffsetToCamera = 15;


    private void Start()
    {

        for (int i = 0; i < itemSpawnList.items.Count; i++)
        {
            SpawnItemAtRandomLocation(i);
        }


    }

    private void SpawnItemAtRandomLocation(int spawnIndex) { 
        float randomX  = Random.Range(spawnPadding, 1f - spawnPadding);
        float randomY  = Random.Range(spawnPadding, 1f - spawnPadding);
        float distanceToFloor = mainCamera.transform.position.y;

        Vector3 viewportPoint = new Vector3(randomX, randomY, distanceToFloor);
        Vector3 spawnWorldPos = mainCamera.ViewportToWorldPoint(viewportPoint + new Vector3(0, 0, spawnOffsetToCamera));

        spawnWorldPos.y = 0;

        Instantiate(itemSpawnList.items[spawnIndex].itemPrefab, spawnWorldPos, Quaternion.identity);
    }   
}
