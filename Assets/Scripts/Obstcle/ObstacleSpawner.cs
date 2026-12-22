using System.Collections;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] Obstacle;
    //int obstacleCount = 10;
    [SerializeField] float obstacleSpawnTime = 5f;
    [SerializeField] float randomXLeftClamp = -3f;
    [SerializeField] float randomXRightClamp = 3f;
    [SerializeField] float randomZLeftClamp = 10f;
    [SerializeField] float randomZRightClamp = 20f;
    [SerializeField] float randomYLeftClamp = 2f;
    [SerializeField] float randomYRightClamp = 7f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnObstacleCoroutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnObstacle()
    {
        float randomX = Random.Range(randomXLeftClamp, randomXRightClamp);
        float randomZ = Random.Range(randomZLeftClamp, randomZRightClamp);
        float randomY = Random.Range(randomYLeftClamp, randomYRightClamp);

        Vector3 spawnPosition = new Vector3(randomX, randomY, randomZ);
        Instantiate(Obstacle[Random.Range(0, Obstacle.Length)], spawnPosition, Random.rotation);
    }

    IEnumerator SpawnObstacleCoroutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(obstacleSpawnTime);
            SpawnObstacle();
        }
    }
}
