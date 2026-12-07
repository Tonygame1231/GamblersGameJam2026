using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    PlayerInput _input;
    Rigidbody2D _rb;

    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Movement();
    }

    void Movement()
    {
        Vector2 moveDirection = _input.MoveDirection;

        _rb.linearVelocity = moveDirection * moveSpeed;
    }
}
