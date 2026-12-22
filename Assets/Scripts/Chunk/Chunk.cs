using UnityEngine;
using System.Collections.Generic;
public class Chunk : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] float[] lanes = {-2.5f, 0f, 2.5f};
    List<int> availableLanes = new List<int> {0, 1, 2};

    float appleSpawnChance = 0.3f; // 30% chance to spawn an apple
    float coinSpawnChance = 0.3f; // 30% chance to spawn a coin
    float spaceBetweenCoins = 1.0f; // Space between coins in a row
    List<GameObject> Fences = new List<GameObject>();
    List<GameObject> Apples = new List<GameObject>();
    List<GameObject> Coins = new List<GameObject>();
    void Start()
    {
        SpawnFence();
        SpawnApple();
        SpawnCoin();
    }

    int SelectRandomLane()
    {
        if (availableLanes.Count == 0)
        {
            return -1; // No available lanes
        }

        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }

    void SpawnFence()
    {    
        int fenceCount = Random.Range(0, 3); // Randomly choose between 0 or 1 or 2 fences

        for (int i = 0; i < fenceCount; i++)
        {
            int selectedLane = SelectRandomLane();
            if (selectedLane == -1)
            {
                return; // No available lanes to spawn a fence
            }
            Vector3 spawnPosition = new Vector3(
                lanes[selectedLane],
                transform.position.y,
                transform.position.z
            );
            GameObject fenceInstance = Instantiate(fencePrefab, spawnPosition, Quaternion.identity, this.transform);   
            Fences.Add(fenceInstance);
        }
    }

    public void SpawnApple()
    {
        if(Random.value > appleSpawnChance || availableLanes.Count == 0)
        {
            return; // No available lanes to spawn an apple
        }

        int selectedLane = SelectRandomLane();
        if (selectedLane == -1)
        {
            return; // No available lanes to spawn an apple
        }
        Vector3 spawnPosition = new Vector3(
            lanes[selectedLane],
            transform.position.y, // Adjust the height as needed
            transform.position.z
        );
        GameObject appleInstance = Instantiate(applePrefab, spawnPosition, Quaternion.identity, this.transform);   
        Apples.Add(appleInstance);
    }

    public void SpawnCoin()
    {
        if(Random.value > coinSpawnChance || availableLanes.Count == 0)
        {
            return; // No available lanes to spawn a coin
        }

        int selectedLane = SelectRandomLane();
        if (selectedLane == -1)
        {
            return; // No available lanes to spawn a coin
        }

        int coinCount = Random.Range(1, 6); // Randomly choose between 1 to 5 coins
        for (int i = 0; i < coinCount; i++)
        {
            Vector3 spawnPosition = new Vector3(
                lanes[selectedLane],
                transform.position.y, // Adjust the height as needed
                transform.position.z + (i * spaceBetweenCoins) // Space out the coins
            );
            GameObject coinInstance = Instantiate(coinPrefab, spawnPosition, Quaternion.identity, this.transform);   
            Coins.Add(coinInstance);    
        }
    }

    public void ChangeChunkObjects()
    {
        // Implement logic to change the objects in the chunk if needed
        RemoveChunkObjects();
        ResetAvailableLanes();
        SpawnFence();
        SpawnApple();
        SpawnCoin();
    }

    void RemoveChunkObjects()
    {
        // Implement logic to remove objects from the chunk if needed
        foreach (var fence in Fences)
        {
            Destroy(fence);
        }
        Fences.Clear();

        foreach (var apple in Apples)
        {
            Destroy(apple);
        }
        Apples.Clear();

        foreach (var coin in Coins)
        {
            Destroy(coin);
        }
        Coins.Clear();
    }

    void ResetAvailableLanes()
    {
        availableLanes = new List<int> {0, 1, 2};
    }
}