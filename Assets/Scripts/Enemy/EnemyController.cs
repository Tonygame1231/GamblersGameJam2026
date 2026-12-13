using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] public Weapon equippedWeapon;
    [SerializeField] public SpriteRenderer weaponVisual;
    [SerializeField] public int enemyProjectileLayer;

    [Header("Effects")]
    [SerializeField] private ParticleSystem dustParticle;

    public bool canMove = true;

    public EnemyStats _enemyStats;
    public Health _health;
    Rigidbody2D _rb;
    Animator _animator;

    private Transform _player;
    private bool _prevCanMove;
    private bool _retreating = false;
    private float _weaponCooldown;

    public float distance;

    [SerializeField] private float _retreatBuffer = 0.5f;
    [SerializeField] private float _stopThreshold = 0.25f;

    private void Awake()
    {
        _enemyStats = GetComponent<EnemyStats>();
        _health = GetComponent<Health>();
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _player = FindAnyObjectByType<PlayerController>().transform;

        _prevCanMove = _health.canMove;
    }

    private void Update()
    {
        if (_player != null)
        {
            HandleWeapon();
        }

        HandleHealth();
    }

    private void FixedUpdate()
    {
        if (_player != null)
            Movement();
    }

    private void Movement()
    {
        if (_prevCanMove != _health.canMove)
        {
            canMove = _health.canMove;
            _prevCanMove = _health.canMove;
        }

        if (!canMove)
            return;

        Vector2 toPlayer = _player.position - transform.position;
        float distance = toPlayer.magnitude;

        if (distance <= Mathf.Epsilon)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        float retreatDistance = equippedWeapon.range * _enemyStats.RetreatDistanceMultiplier;
        float safeDistance = equippedWeapon.range * _enemyStats.SafeDistanceMultiplier;

        Vector2 direction = toPlayer / distance;
        float retreatEnterDistance = retreatDistance - _retreatBuffer;
        float retreatExitDistance = safeDistance + _retreatBuffer;

        if (!_retreating && distance < retreatEnterDistance)
        {
            _retreating = true;
        }
        else if (_retreating && distance > retreatExitDistance)
        {
            _retreating = false;
        }

        if (_retreating)
        {
            _rb.linearVelocity = -direction * _enemyStats.MoveSpeed;
            dustParticle.Play();
        }
        else if (distance > retreatExitDistance + _stopThreshold)
        {
            _rb.linearVelocity = direction * _enemyStats.MoveSpeed;
            dustParticle.Play();
        }
        else
        {
            _rb.linearVelocity = Vector2.zero;
        }
    }

    private void HandleWeapon()
    {
        if (equippedWeapon == null)
        {
            weaponVisual.sprite = null;
            return;
        }

        Vector2 toPlayer = _player.position - transform.position;
        float distance = toPlayer.magnitude;

        weaponVisual.sprite = equippedWeapon.weaponSprite;

        Vector2 direction = toPlayer / distance;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion aimRotation = Quaternion.Euler(0f, 0f, angle);

        weaponVisual.transform.position = equippedWeapon.positionOffset + transform.position + (aimRotation * (Vector3)equippedWeapon.relativePositionOffset);
        weaponVisual.transform.rotation = Quaternion.Euler(0f, 0f, angle + equippedWeapon.rotationOffset.z);

        weaponVisual.flipY = Mathf.Abs(angle) > 90f;

        if (_weaponCooldown > 0f)
            _weaponCooldown -= Time.deltaTime;

        if (_weaponCooldown <= 0f && distance <= equippedWeapon.range)
        {
            Vector3 spawnPos = weaponVisual.transform.position + (aimRotation * (Vector3)equippedWeapon.projectileSpawnPosition);

            Bullet projectile = Instantiate(equippedWeapon.projectile, spawnPos, aimRotation).GetComponent<Bullet>();
            projectile.gameObject.layer = enemyProjectileLayer;
            projectile.speed = equippedWeapon.projectileSpeed;
            projectile.despawnTimer = equippedWeapon.range / equippedWeapon.projectileSpeed;
            projectile.damageAmount = 1;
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
