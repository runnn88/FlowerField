using UnityEngine;

public class FlowerSpawnPointGenerator : MonoBehaviour
{
    [ContextMenu("Generate Spawn Points")]
    void Generate()
    {
        for (int i = 0; i < 60; i++)
        {
            GameObject point = new GameObject("SpawnPoint_" + i);

            point.transform.parent = transform;

            point.transform.localPosition = new Vector3(
                Random.Range(-40f, 40f),
                0f,
                Random.Range(-40f, 40f)
            );
        }
    }
}