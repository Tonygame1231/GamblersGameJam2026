using UnityEngine;

public class PlayerHealth : Health
{
    [SerializeField] public float iFrameDuration = 1.3f;
    private float iFrameTimer = 0f;

    [SerializeField] private HealthUI _healthUI;

    protected override void Awake()
    {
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
}
