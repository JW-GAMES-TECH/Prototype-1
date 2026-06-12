using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Movement tuning (can be adjusted in the Inspector)
    public float speed = 5.0f;
    public float turnSpeed = 8f;

    // Input action for movement
    public InputAction moveAction;
    public Vector2 moveInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        // Move the vehicle forward

        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveInput.y);
        // Turn the vehicle
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * moveInput.x);
       







    }
}
