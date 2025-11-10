using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    [SerializeField] private Transform weaponPivot; // The part that rotates (e.g., gun or turret)
    [SerializeField] private Camera mainCamera;     // Main camera for raycasting
    private PlayerInputHandler input;

    private void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
    }

    private void Update()
    {
        // --- Mouse Aiming ---
        // Convert screen position (Vector2 from Input System) to a ray in world space
        Ray ray = mainCamera.ScreenPointToRay(input.AimInput);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            // Get the point on the ground where the ray hits
            Vector3 lookPoint = hit.point;

            // Calculate direction from player to hit point
            Vector3 direction = lookPoint - transform.position;

            // Keep rotation flat (ignore Y axis)
            direction.y = 0f;

            // Rotate weapon pivot toward the target point
            if (direction.sqrMagnitude > 0.01f)
            {
                weaponPivot.rotation = Quaternion.LookRotation(direction);
            }
        }

        // --- Right Stick Aiming (Gamepad) ---
        // If AimInput is from the right stick, it's a Vector2 (X, Y)
        // Convert to Vector3 for world space rotation:
        if (input.AimInput.sqrMagnitude > 0.01f)
        {
            Vector3 aimDir = new Vector3(input.AimInput.x, 0f, input.AimInput.y);
            weaponPivot.rotation = Quaternion.LookRotation(aimDir);
        }
    }
}