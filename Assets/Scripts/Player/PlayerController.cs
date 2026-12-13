using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(PlayerStats))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] public Weapon equippedWeapon;
    [SerializeField] public SpriteRenderer weaponVisual;
    [SerializeField] public int playerProjectileLayer;

    [Header("Effects")]
    [SerializeField] private ParticleSystem dustParticle;

    public bool canMove = true;

    public PlayerStats _playerStats;
    public Health _health;
    PlayerInput _input;
    Rigidbody2D _rb;
    Animator _animator;

    private bool _prevCanMove;
    private float _weaponCooldown;

    private void Awake()
    {
        _playerStats = GetComponent<PlayerStats>();
        _health = GetComponent<Health>();
        _input = GetComponent<PlayerInput>();
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();

        _prevCanMove = _health.canMove;
    }

    private void Update()
    {
        HandleWeapon();
        HandleHealth();
    }

    private void FixedUpdate()
    {
        Movement();
    }

    private void Movement()
    {
        float moveSpeed = _playerStats.MoveSpeed;
        if (_prevCanMove != _health.canMove)
        {
            canMove = _health.canMove;
            _prevCanMove= _health.canMove;
        }

        if (!canMove)
            return;

        Vector2 moveDirection = _input.MoveDirection;

        if (moveDirection != Vector2.zero)
        {
            dustParticle.Play();
            _animator.SetBool("isWalking", true);
            _animator.SetFloat("LastInputX", moveDirection.x);
            _animator.SetFloat("LastInputY", moveDirection.y);
        }
        else
        {
            _animator.SetBool("isWalking", false);
        }

        _animator.SetFloat("InputX", moveDirection.x);
        _animator.SetFloat("InputY", moveDirection.y);

        _rb.linearVelocity = moveDirection * moveSpeed;
    }

    private void HandleWeapon()
    {
        if(equippedWeapon == null)
        {
            weaponVisual.sprite = null;
            return;
        }

        Vector3 mousePos = _input.MousePosition;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);

        weaponVisual.sprite = equippedWeapon.weaponSprite;

        Vector2 direction = mousePos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion aimRotation = Quaternion.Euler(0f, 0f, angle);

        weaponVisual.transform.position = equippedWeapon.positionOffset + transform.position + (aimRotation * (Vector3)equippedWeapon.relativePositionOffset);
        weaponVisual.transform.rotation = Quaternion.Euler(0f, 0f, angle + equippedWeapon.rotationOffset.z);

        weaponVisual.flipY = Mathf.Abs(angle) > 90f;

        if (_weaponCooldown > 0f)
            _weaponCooldown -= Time.deltaTime;

        if (_input.Shoot && _weaponCooldown <= 0f)
        {
            Vector3 spawnPos = weaponVisual.transform.position + (aimRotation * (Vector3)equippedWeapon.projectileSpawnPosition);

            Bullet projectile = Instantiate(equippedWeapon.projectile, spawnPos, aimRotation).GetComponent<Bullet>();
            projectile.gameObject.layer = playerProjectileLayer;
            projectile.speed = equippedWeapon.projectileSpeed;
            projectile.despawnTimer = equippedWeapon.range / equippedWeapon.projectileSpeed;
            projectile.damageAmount = equippedWeapon.damageAmount;
            projectile.knockbackDuration = equippedWeapon.knockbackDuration;
            projectile.knockbackPower = equippedWeapon.knockbackPower;

            _weaponCooldown = equippedWeapon.useCooldown;
        }
    }

    private void HandleHealth()
    { 
        if (_health == null)
            return;

        float health = _health.health;
    }
}
