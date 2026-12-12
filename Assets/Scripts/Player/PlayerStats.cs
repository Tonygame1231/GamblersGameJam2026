using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private PlayerBaseStats playerStats;
    private List<Trinket> storedTrinkets = new();

    public float MoveSpeed { get; private set;  }
    public float IFrameDuration { get; private set; }
    public float MaxHealth { get; private set; }
    public float KnockbackResistance { get; private set; }

    PlayerHealth _playerHealth;

    private void Awake()
    {
        _playerHealth = GetComponent<PlayerHealth>();
        CalculateStats();
    }

    public void AddTrinket(Trinket trinket)
    {
        storedTrinkets.Add(trinket);
        CalculateStats();
    }

    private void CalculateStats()
    {
        float moveSpeed = playerStats.moveSpeed;
        float iFrameDuration = playerStats.iFrameDuration;
        float maxHealth = playerStats.maxHealth;
        float knockbackResistance = playerStats.knockbackResistance;

        foreach (var trinket in storedTrinkets)
        {
            moveSpeed += trinket.modifyMoveSpeed;
            iFrameDuration += trinket.modifyIFrameDurarion;
            maxHealth += trinket.modifyMaxHealth;
            knockbackResistance += trinket.modifyKnockbackResistance;
        }

        if (MaxHealth != maxHealth)
        {
            _playerHealth.SetMaxHP(maxHealth);
        }

        MoveSpeed = Mathf.Max(1f, moveSpeed);
        IFrameDuration = Mathf.Clamp(iFrameDuration, 0.2f, 4f);
        MaxHealth = Mathf.Max(1f, maxHealth);
        KnockbackResistance = Mathf.Clamp(knockbackResistance, 0.2f, 5f);
    }
}
