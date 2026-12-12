using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour, InputActions.IPlayerActions
{
    public Vector2 MousePosition;
    public Vector2 MoveDirection;

    public bool Shoot;

    InputActions _input;

    private void Awake()
    {
        _input = new InputActions();
    }

    private void OnEnable()
    {
        _input.Player.SetCallbacks(this);
        _input.Player.Enable();
    }

    private void OnDisable()
    {
        _input.Player.Disable();
        _input.Player.RemoveCallbacks(this);
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        Shoot = context.performed;
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        
    }

    public void OnMouse(InputAction.CallbackContext context)
    {
        MousePosition = context.ReadValue<Vector2>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveDirection = context.ReadValue<Vector2>();
    }

    public void OnNext(InputAction.CallbackContext context)
    {
        
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
        
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        
    }
}
