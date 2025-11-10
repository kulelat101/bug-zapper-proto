using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public Vector2 AimInput { get; private set; }
    public bool IsFiring { get; private set; }
    public bool ReloadPressed { get; private set; }
    public bool SwitchWeaponPressed { get; private set; }

    // Called by Player Input component
    public void OnMove(InputAction.CallbackContext context)
    {
        Debug.Log("OnMove called!");
        MoveInput = context.ReadValue<Vector2>();
    }


    public void OnAim(InputAction.CallbackContext context)
    {
        AimInput = context.ReadValue<Vector2>(); // For right stick or mouse position
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        IsFiring = context.ReadValue<float>() > 0;
    }

    public void OnReload(InputAction.CallbackContext context)
    {
        if (context.performed)
            ReloadPressed = true;
    }

    public void OnNextWeapon(InputAction.CallbackContext context)
    {
        if (context.performed)
            SwitchWeaponPressed = true;
    }

    private void LateUpdate()
    {
        // Reset one-time presses after each frame
        ReloadPressed = false;
        SwitchWeaponPressed = false;
    }
}