using UnityEngine;

public class ChunkGenerator : MonoBehaviour
{
    [Header("Spawn Point Parents")]
    public Transform largeSpawnPointsParent;
    public Transform flowerSpawnPointsParent;

    [Header("Large Environment Prefabs")]
    public GameObject[] largePrefabs;

    [Header("Flower Prefabs")]
    public GameObject[] flowerPrefabs;

    [Header("Spawn Chances")]
    [Range(0f, 1f)]
    public float largeSpawnChance = 0.7f;

    [Range(0f, 1f)]
    public float flowerSpawnChance = 0.9f;

    [ContextMenu("Generate Chunk")]
    public void GenerateChunk()
    {
        SpawnLargeObjects();
        SpawnFlowers();
    }

    void SpawnLargeObjects()
    {
        foreach (Transform spawnPoint in largeSpawnPointsParent)
        {
            // Random chance
            if (Random.value > largeSpawnChance)
                continue;

            // Pick random prefab
            GameObject prefab =
                largePrefabs[Random.Range(0, largePrefabs.Length)];

            // Spawn
            Instantiate(
                prefab,
                spawnPoint.position,
                Quaternion.Euler(
                    0,
                    Random.Range(0f, 360f),
                    0
                ),
                transform
            );
        }
    }

    void SpawnFlowers()
    {
        foreach (Transform spawnPoint in flowerSpawnPointsParent)
        {
            // Random chance
            if (Random.value > flowerSpawnChance)
                continue;

            // Pick random flower
            GameObject prefab =
                flowerPrefabs[Random.Range(0, flowerPrefabs.Length)];

            // Spawn
            Instantiate(
                prefab,
                spawnPoint.position,
                Quaternion.identity,
                transform
            );
        }
    }
}