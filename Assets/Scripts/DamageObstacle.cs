using System.Runtime.CompilerServices;
using UnityEngine;

public class DamageObstacle : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private float damageAmount = 2f;

    [Header("Player")]
    [SerializeField] private float playerDamageAmount = 1f;
    [SerializeField] private float knockbackPower = 5f;
    [SerializeField] private float knockbackDuration = 0.1f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerHealth>())
        {
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
            health.Knockback(transform, knockbackPower, knockbackDuration);
            health.Damage(playerDamageAmount);
        }
        else if (collision.gameObject.GetComponent<Health>())
        {
            Health health = collision.gameObject.GetComponent<Health>();
            health.Knockback(transform, knockbackPower, knockbackDuration);
            health.Damage(damageAmount);
        }
    }
}
