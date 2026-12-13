using UnityEngine;

public class PlayerHealth : Health
{
    private float iFrameTimer = 0f;

    [SerializeField] private HealthUI _healthUI;
    PlayerController _player;
    PlayerStats _playerStats;

    protected override void Awake()
    {
        _player = GetComponent<PlayerController>();
        _playerStats = GetComponent<PlayerStats>();

        maxHealth = _playerStats.MaxHealth;

        base.Awake();

        _healthUI.RefreshHealth(Mathf.RoundToInt(health), 
                                Mathf.RoundToInt(maxHealth));
    }

    protected override void Update()
    {
        base.Update();

        if (iFrameTimer > 0f)
            iFrameTimer -= Time.deltaTime;
    }

    public override void Damage(float amount)
    {
        float iFrameDuration = _playerStats.IFrameDuration;
        knockbackResistance = _playerStats.KnockbackResistance;

        if (iFrameTimer > 0f || amount <= 0f) return;

        base.Damage(amount);

        iFrameTimer = iFrameDuration;

        _healthUI.RefreshHealth(Mathf.RoundToInt(health),
                                Mathf.RoundToInt(maxHealth));
    }

    public override void Heal(float amount)
    {
        base.Heal(amount);

        _healthUI.RefreshHealth(Mathf.RoundToInt(health),
                                Mathf.RoundToInt(maxHealth));
    }

    public override void Death()
    {
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, transform.rotation);
        canMove = false;
        gameObject.SetActive(false);
    }

    public void ChangeMaxHP(float amount)
    {
        maxHealth = Mathf.Clamp(maxHealth + amount, 1, 15);
        if (amount > 0)
            Heal(amount);

        _healthUI.RefreshHealth(Mathf.RoundToInt(health),
                                Mathf.RoundToInt(maxHealth));
    }

    public override void SetMaxHP(float amount)
    {
        float prevMaxHealth = maxHealth;
        maxHealth = Mathf.Clamp(amount, 1, 15);
        if (prevMaxHealth < maxHealth)
            Heal(amount - prevMaxHealth);

        _healthUI.RefreshHealth(Mathf.RoundToInt(health),
                                Mathf.RoundToInt(maxHealth));
    }
}
