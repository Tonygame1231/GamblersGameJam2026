using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
	[field: SerializeField] public virtual float maxHealth { get; protected set; } = 100;
    [field: SerializeField] public virtual float health { get; protected set; }  = 100;

    [field: SerializeField] public virtual float regenRate { get; protected set; } = 0;
    [field: SerializeField] public virtual float knockbackResistance { get; protected set; } = 1f;
    // TODO: Make a delay between damage and regen start

    [field: SerializeField] public bool destroyOnDeath = true;
    [field: SerializeField] public GameObject deathEffect;
    
    public bool canMove = true;
    private DamageVFX _vfx;
    private Rigidbody2D _rb;

    protected virtual void Awake() 
	{
        _vfx = GetComponent<DamageVFX>();
        _rb = GetComponent<Rigidbody2D>();

        health = maxHealth;
	}

	protected virtual void Update()
	{
		Heal(regenRate * Time.deltaTime);
	}
	
	public virtual void Damage(float amount)
	{
		health = Mathf.Clamp(health - amount, 0, maxHealth);

        if (_vfx != null)
            _vfx.PlayDamageFlash();

        if (health == 0f)
            Death();
    }

    public virtual void Heal(float amount)
    {
        health = Mathf.Clamp(health + amount, 0, maxHealth);
    }

    public virtual void SetMaxHP(float amount)
    {
        float prevMaxHealth = maxHealth;
        maxHealth = Mathf.Max(amount, 1f);
        if (prevMaxHealth < maxHealth)
            Heal(amount - prevMaxHealth);
    }

    public virtual void Death()
    {
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    public void Knockback(Transform origin, float knockbackPower, float knockbackDuration)
    {
        if (_rb != null)
            StartCoroutine(KnockbackRoutine(origin, knockbackPower / knockbackResistance, knockbackDuration));
    }

    public void Knockback(Vector3 knockbarDir, float knockbackPower, float knockbackDuration)
    {
        if (_rb != null)
            StartCoroutine(KnockbackRoutine(knockbarDir, knockbackPower / knockbackResistance, knockbackDuration));
    }

    private IEnumerator KnockbackRoutine(Transform origin, float knockbackPower, float knockbackDuration)
    {
        canMove = false;

        Vector2 direction = (transform.position - origin.position).normalized;
        _rb.linearVelocity = direction * knockbackPower;

        yield return new WaitForSeconds(knockbackDuration);

        canMove = true;
    }

    private IEnumerator KnockbackRoutine(Vector3 knockbarDir, float knockbackPower, float knockbackDuration)
    {
        canMove = false;

        _rb.linearVelocity = knockbarDir * knockbackPower;

        yield return new WaitForSeconds(knockbackDuration);

        canMove = true;
    }
}
