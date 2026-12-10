using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem dustParticle;

    Health _health;

    PlayerInput _input;
    Rigidbody2D _rb;

    private void Awake()
    {
        _health = GetComponent<Health>();

        _input = GetComponent<PlayerInput>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Movement();
        HandleHealth();
    }

    private void Movement()
    {
        Vector2 moveDirection = _input.MoveDirection;

        if (moveDirection != Vector2.zero)
            dustParticle.Play();

        _rb.linearVelocity = moveDirection * moveSpeed;
    }

    private void HandleHealth()
    {
        if (_health == null)
            return;

        float health = _health.health;


    }
}
