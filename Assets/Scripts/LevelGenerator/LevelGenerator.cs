using UnityEngine;
using Unity.VisualScripting;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] CameraController Camera;
    [SerializeField] Transform ChunkParentTransform;    //parent transform of the chunks
    //GameObject[] Chunks = new GameObject[12];   //list to hold the chunks
    [SerializeField] List<GameObject> ActiveChunks = new List<GameObject>();   //list to hold the chunks
    [SerializeField] List<GameObject> InactiveChunks = new List<GameObject>();   //list to hold the inactive chunks
    [SerializeField] GameObject ChunkPrefab;    //single chunk prefab
    float chunkWidth = 10f;
    [SerializeField] float minMovementSpeed = 2f;
    [SerializeField] float maxMovementSpeed = 20f;
    [SerializeField] float movementSpeed = 10f;
    [SerializeField] int numberOfChunks = 12;   //number of chunks to spawn at the start
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] int maxInactiveChunksCount = 6;
    [SerializeField] GameObject CheckpointPrefab;
    int spanwCheckpointAtIndex = 5;
    void Start()
    {
        SpawnChunks();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        MoveChunks();
    }
    public void ChangeMovementSpeed(float value)
    {   
        movementSpeed = Mathf.Clamp(movementSpeed += value, minMovementSpeed, maxMovementSpeed);
        if(movementSpeed > minMovementSpeed && movementSpeed < maxMovementSpeed)
        {
            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y - value, Physics.gravity.z - value);
            Camera.ChangeCameraFov(value);
        }
    }

    private void SpawnChunks()
    {
        for (int i = 0; i < numberOfChunks; i++)
        {
            float spawnZ = i * chunkWidth;
            Vector3 spawnPosition = new Vector3(ChunkParentTransform.transform.position.x,
                                                ChunkParentTransform.transform.position.y, 
                                                spawnZ);
            GameObject Chunk;
            Chunk = Instantiate(ChunkPrefab, spawnPosition, Quaternion.identity, ChunkParentTransform);
            ActiveChunks.Add(Chunk);

            if(i == spanwCheckpointAtIndex)
            {
                SpawnCheckPoint(CheckpointPrefab, spawnPosition, Chunk.transform);
            }
        }
    }

    void SpawnCheckPoint(GameObject prefab, Vector3 spawnPos, Transform transform)
    {
        Vector3 CheckPointOffset = new Vector3(0f, 1.50f, 0f);
        Instantiate(prefab, spawnPos + CheckPointOffset, Quaternion.identity, transform);
    }

    void MoveChunks()
    {
        for (int i = 0; i < ActiveChunks.Count; i++)
        {
            ActiveChunks[i].transform.Translate(Vector3.back * movementSpeed * Time.deltaTime);
            if(ActiveChunks[i].transform.position.z < -chunkWidth)
            {
                AddToInactiveChunks(ActiveChunks[i]);
                ActiveChunks.RemoveAt(i);
            }
        }
    }

    private void AddToInactiveChunks(GameObject gameObject)
    {
        InactiveChunks.Add(gameObject);
        gameObject.SetActive(false);
        if(InactiveChunks.Count == maxInactiveChunksCount)
        {
            MoveInactiveChunksToEnd();
        }
    }

    private void MoveInactiveChunksToEnd()
    {
        List<int> SelectIndexes = Enumerable.Range(0, InactiveChunks.Count).ToList();
        for (int i = 0; i < InactiveChunks.Count; i++)
        {
            float backOfChunkZ = (ActiveChunks.Count - 1) * chunkWidth; //(ActiveChunks.Count) * chunkWidth
            Vector3 backOfChunkPosition = new Vector3(ChunkParentTransform.transform.position.x,
                                                    ChunkParentTransform.transform.position.y,
                                                    backOfChunkZ);
            
            // Select a random index from the available indexes
            int randomInactiveChunkIndex = Random.Range(0, SelectIndexes.Count);
            int selectedInactiveChunkIndex = SelectIndexes[randomInactiveChunkIndex];
            SelectIndexes.RemoveAt(randomInactiveChunkIndex);
            // Move the selected inactive chunk to the back of the active chunks
            InactiveChunks[selectedInactiveChunkIndex].transform.position = backOfChunkPosition;
            InactiveChunks[selectedInactiveChunkIndex].GetComponent<Chunk>().ChangeChunkObjects(); // Reset available lanes for the chunk
            InactiveChunks[selectedInactiveChunkIndex].SetActive(true);
            ActiveChunks.Add(InactiveChunks[selectedInactiveChunkIndex]);
    
        }
        InactiveChunks.Clear();
    }

}
