using UnityEngine;

public class Health : MonoBehaviour
{
	[field: SerializeField] public virtual float maxHealth { get; protected set; } = 100;
    [field: SerializeField] public virtual float health { get; protected set; }  = 100;

    [field: SerializeField] public virtual float regenRate { get; protected set; } = 0;
    // TODO: Make a delay between damage and regen start

    protected virtual void Awake() 
	{
		health = maxHealth;
	}

	protected virtual void Update()
	{
		Heal(regenRate * Time.deltaTime);
	}
	
	public virtual void Damage(float amount)
	{
		health = Mathf.Clamp(health - amount, 0, maxHealth);
	}

    public virtual void Heal(float amount)
    {
        health = Mathf.Clamp(health + amount, 0, maxHealth);
    }
}
