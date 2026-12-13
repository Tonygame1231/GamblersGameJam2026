using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] public float speed;
    [SerializeField] public float damageAmount;
    [SerializeField] public float knockbackPower;
    [SerializeField] public float knockbackDuration;
    [SerializeField] public float despawnTimer = 8f;
    [SerializeField] public bool enemy = false;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        despawnTimer -= Time.deltaTime;
        if (despawnTimer < 0)
            Destroy(gameObject);
    }

    private void FixedUpdate()
    {
        if (_rb != null)
        {
            _rb.linearVelocity = transform.right * speed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Health>())
        {
            Health health = collision.gameObject.GetComponent<Health>();
            health.Knockback(transform.right, knockbackPower, knockbackDuration);
            health.Damage(damageAmount);
        }

        Destroy(gameObject);
    }
}
