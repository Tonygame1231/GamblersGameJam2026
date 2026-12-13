using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [SerializeField] private EnemyBaseStats enemyStats;
    //private List<Trinket> storedTrinkets = new(); //make this into effects

    public float MoveSpeed { get; private set; }
    public float MaxHealth { get; private set; }
    public float KnockbackResistance { get; private set; }
    public float RetreatDistanceMultiplier { get; private set; }
    public float SafeDistanceMultiplier { get; private set; }

    Health _enemyHealth;

    private void Awake()
    {
        _enemyHealth = GetComponent<Health>();
        CalculateStats();
    }

    //public void AddTrinket(Trinket trinket)
    //{
    //    storedTrinkets.Add(trinket);
    //    CalculateStats();
    //}

    private void CalculateStats()
    {
        float moveSpeed = enemyStats.moveSpeed;
        float maxHealth = enemyStats.maxHealth;
        float knockbackResistance = enemyStats.knockbackResistance;

        //foreach (var trinket in storedTrinkets)
        //{
        //    moveSpeed += trinket.modifyMoveSpeed;
        //    iFrameDuration += trinket.modifyIFrameDurarion;
        //    maxHealth += trinket.modifyMaxHealth;
        //    knockbackResistance += trinket.modifyKnockbackResistance;
        //}

        if (MaxHealth != maxHealth)
        {
            _enemyHealth.SetMaxHP(maxHealth);
        }

        MoveSpeed = Mathf.Max(1f, moveSpeed);
        MaxHealth = Mathf.Max(1f, maxHealth);
        KnockbackResistance = Mathf.Clamp(knockbackResistance, 0.2f, 5f);

        RetreatDistanceMultiplier = enemyStats.retreatDistanceMultiplier;
        SafeDistanceMultiplier = enemyStats.safeDistanceMultiplier;
    }
}
