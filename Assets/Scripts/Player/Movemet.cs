using UnityEngine;
using UnityEngine.InputSystem;

public class Movemet : MonoBehaviour
{
    Vector2 movementInput;
    [SerializeField] float movementSpeed = 10f;
    [SerializeField] float xClamp = 4f;
    Rigidbody Rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        MovePosition();
    }

    public void Move(InputAction.CallbackContext context)
    {
        movementInput = context.ReadValue<Vector2>();
    }

    void MovePosition()
    {
        // Vector3 Velocity = new Vector3(movementInput.x, 0f, 0f) * movementSpeed * 10 * Time.fixedDeltaTime;
        // Rb.linearVelocity = Velocity;

        Vector3 movementDirection = new Vector3(movementInput.x, 0f, 0f) * movementSpeed * Time.fixedDeltaTime;
        Vector3 newPosition = transform.position + movementDirection;

        // Clamp the new position within the specified bounds
        newPosition.x = Mathf.Clamp(newPosition.x, -xClamp, xClamp);

        Rb.MovePosition(newPosition);
    }
}
