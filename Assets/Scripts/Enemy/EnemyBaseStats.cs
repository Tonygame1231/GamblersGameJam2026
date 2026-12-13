using UnityEngine;

[CreateAssetMenu(fileName = "EnemyBaseStats", menuName = "Scriptable Objects/EnemyBaseStats")]
public class EnemyBaseStats : ScriptableObject
{
    public float moveSpeed = 5.2f;
    public float maxHealth = 100f;
    public float knockbackResistance = 1f;
    public float retreatDistanceMultiplier = 0.5f;
    public float safeDistanceMultiplier = 0.8f;
}
