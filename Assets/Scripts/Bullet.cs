using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] public float speed = 15f;
    [SerializeField] public float damageAmount = 18f;
    [SerializeField] public float knockbackPower = 2f;
    [SerializeField] public float knockbackDuration = 0.1f;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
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
        if (collision.gameObject.tag == "Player")
            return;

        if (collision.gameObject.GetComponent<Health>())
        {
            Health health = collision.gameObject.GetComponent<Health>();
            health.Knockback(transform, knockbackPower, knockbackDuration);
            health.Damage(damageAmount);
        }

        Destroy(gameObject);
    }
}
