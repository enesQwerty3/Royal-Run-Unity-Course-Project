using UnityEngine;

public abstract class ObstacleBase : MonoBehaviour
{
    GameObject DestroyObstaclePos;
    protected GameObject LevelGenerator;
    const string PlayerTag = "Player";
    const string LevelGeneratorTag = "LevelGenerator";
    const string DestroyObstaclePosTag = "DestroyObstaclePos";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] protected bool destroyableObject = false;

   protected virtual void Start()
   {
        if (destroyableObject)
        {
            DestroyObstaclePos = GameObject.FindGameObjectWithTag(DestroyObstaclePosTag);
            Destroy(this, 7f);
            
        }
        
        LevelGenerator = GameObject.FindGameObjectWithTag(LevelGeneratorTag);
   }

    protected virtual void Update()
    {
        if (destroyableObject)
        {
            CheckDestroyObstacle();
        }
    }


    protected virtual void OnCollisionEnter(Collision other)
    {
        switch (other.gameObject.tag)
        {
            case PlayerTag:
                OnPlayerCollision();
                break;

            default:
                break;
        }
    }
    void CheckDestroyObstacle()
    {
        if(transform.position.z < DestroyObstaclePos.transform.position.z || transform.position.y < DestroyObstaclePos.transform.position.y)
        {
            Destroy(gameObject);
        }
    }
    protected abstract void OnPlayerCollision();
}
