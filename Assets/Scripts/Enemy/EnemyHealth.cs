using UnityEngine;

public class EnemyHealth : Health
{
    private EnemyStats _enemyStats;

    protected override void Awake()
    {
        _enemyStats = GetComponent<EnemyStats>();

        maxHealth = _enemyStats.MaxHealth;

        base.Awake();
    }

    private void Start()
    {
        knockbackResistance = _enemyStats.KnockbackResistance;
    }
}
