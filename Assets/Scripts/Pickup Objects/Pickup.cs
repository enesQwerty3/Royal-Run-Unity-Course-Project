using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 200f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision Other)
    {
        if(Other.gameObject.CompareTag("Player"))
        {
            OnPickupCollected();
            gameObject.SetActive(false);
        }
    }

    protected abstract void OnPickupCollected();
}
