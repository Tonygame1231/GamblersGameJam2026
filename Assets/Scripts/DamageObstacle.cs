using System.Runtime.CompilerServices;
using UnityEngine;

public class DamageObstacle : MonoBehaviour
{
    [SerializeField] private float damageAmount = 2f;
    [SerializeField] private float playerDamageAmount = 1f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerHealth>())
        {
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
            health.Damage(playerDamageAmount);
        }
        else if (collision.gameObject.GetComponent<Health>())
        {
            Health health = collision.gameObject.GetComponent<Health>();
            health.Damage(damageAmount);
        }
    }
}
