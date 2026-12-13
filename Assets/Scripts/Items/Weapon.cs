using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Items/Weapon")]
public class Weapon : ScriptableObject
{
    [Header("Main")]
    [SerializeField] public string weaponName;
    [SerializeField] public Sprite weaponSprite;

    [SerializeField] public Vector3 positionOffset;
    [SerializeField] public Vector3 relativePositionOffset;
    [SerializeField] public Vector3 rotationOffset;

    [Header("Weapon")]
    [SerializeField] public float useCooldown;
    [SerializeField] public GameObject projectile;
    [SerializeField] public Vector3 projectileSpawnPosition;

    [Header("Projectile")]
    [SerializeField] public float damageAmount;
    [SerializeField] public float projectileSpeed;
    [SerializeField] public float range;
    [SerializeField] public float knockbackPower;
    [SerializeField] public float knockbackDuration;

    [Header("Melee")]
    [SerializeField] public bool isMelee;
}
