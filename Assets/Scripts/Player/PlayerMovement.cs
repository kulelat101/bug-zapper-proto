using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody rb;
    private PlayerInputHandler input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInputHandler>();
    }

    private void FixedUpdate()
    {
        // Input.MoveInput is a Vector2 from the Input System (X = horizontal, Y = vertical)
        // For 3D top-down movement, we map:
        //   input.MoveInput.x → X axis in world space
        //   input.MoveInput.y → Z axis in world space
        // Y stays 0 because we don't want vertical movement in world space.
        Vector3 moveDirection = new Vector3(input.MoveInput.x, 0f, input.MoveInput.y);

        // Apply movement speed
        Vector3 velocity = moveDirection * moveSpeed;

        // Set Rigidbody velocity for smooth physics-based movement
        rb.linearVelocity = velocity;
    }
}