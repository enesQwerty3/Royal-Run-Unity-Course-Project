using UnityEngine;

public class Apple : Pickup
{
    [SerializeField] float movementSpeedIncreaseFactor = 2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void IncreaseMovementSpeed(float value)
    {
        GameObject.FindGameObjectWithTag("LevelGenerator").GetComponent<LevelGenerator>().ChangeMovementSpeed(value);
    }

    protected override void OnPickupCollected()
    {
        IncreaseMovementSpeed(movementSpeedIncreaseFactor);
    }
}   
