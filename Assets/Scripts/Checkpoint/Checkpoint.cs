using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    GameObject GameManager;
    [SerializeField] float increaseTimeAmount = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager = GameObject.FindGameObjectWithTag("GameManager");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision other) {
        if (other.gameObject.CompareTag("Player"))
        {
            GameManager.GetComponent<GameManager>().IncreaseTime(increaseTimeAmount);
        }    
    }
}
