using UnityEngine;
public class Obstacle : ObstacleBase
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

    protected override void OnCollisionEnter(Collision other)
    {
        base.OnCollisionEnter(other);  
    }

    protected override void OnPlayerCollision()
    {
        if (destroyableObject)
        {
            Destroy(gameObject);
        }
        
        LevelGenerator.GetComponent<LevelGenerator>().ChangeMovementSpeed(-2f);
    }
}
