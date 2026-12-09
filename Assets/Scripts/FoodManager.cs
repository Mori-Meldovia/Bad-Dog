using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class FoodManager : MonoBehaviour
{
    [SerializeField] private GameObject[] foodPrefabs;

    [SerializeField] private float spawnHeight = 0.1f;

    [SerializeField] private Terrain terrain;

    [Header("Surface Placement")]
    [Tooltip("Food can land on top of objects (courts, benches, rocks) up to this high above the terrain. Spots higher than this (roofs, trees) are skipped.")]
    [SerializeField] private float maxSurfaceHeight = 2f;
    [Tooltip("How many random spots to try before falling back to the terrain height.")]
    [SerializeField] private int maxSpawnAttempts = 10;

    private Vector3 _terrainPosition;
    private Vector3 _terrainSize;
    // Start is called before the first frame update
    void Start()
    {
        _terrainPosition = terrain.GetPosition();
        _terrainSize = terrain.terrainData.size;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Spawn a random food at a given location
    public void SpawnFood()
    {
        Vector3 spawnPoint = GetRandomPosition();
        
        // Pick a random food to spawn
        int randomIndex = Random.Range(0,  foodPrefabs.Length);
        GameObject randomFood = foodPrefabs[randomIndex];
        
        // Makes the food hover a bit off the ground to avoid clipping
        Vector3 hoverSpawn = new Vector3(spawnPoint.x, spawnPoint.y + spawnHeight, spawnPoint.z);
        Instantiate(randomFood, hoverSpawn, Quaternion.identity);
    }

    public void SpawnFood(int amount)
    {
        for (int i=0; i<amount; i++)
        {
            SpawnFood();
        }
    }

    private Vector3 GetRandomPosition()
    {
        if (terrain)
        {
            Vector3 fallback = Vector3.zero;
            float rayStartY = _terrainPosition.y + _terrainSize.y + 10f;

            for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
            {
                float randomX = Random.Range(_terrainPosition.x, _terrainPosition.x + _terrainSize.x);
                float randomZ = Random.Range(_terrainPosition.z, _terrainPosition.z + _terrainSize.z);
                float groundY = terrain.SampleHeight(new Vector3(randomX, 0f, randomZ)) + _terrainPosition.y;
                fallback = new Vector3(randomX, groundY, randomZ);

                // Cast down from above everything so the food lands on the first solid
                // surface: the terrain, or the top of a court, rock, etc.
                // Triggers (like other food) are ignored.
                Vector3 rayStart = new Vector3(randomX, rayStartY, randomZ);
                if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, Mathf.Infinity,
                                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    // Skip spots that are too high (roofs, tree tops) and try again
                    if (hit.point.y - groundY <= maxSurfaceHeight)
                    {
                        return hit.point;
                    }
                }
                else
                {
                    return fallback;
                }
            }

            return fallback;
        }
        else
        {
            // For testing purposes before terrain is installed
            float randomX = Random.Range(-10f, 10f);
            float randomZ = Random.Range(-10f, 10f);
            float randomY = 0f;
            return new Vector3(randomX, randomY, randomZ);
        }
    }
}
