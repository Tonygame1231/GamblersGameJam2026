using UnityEngine;

[CreateAssetMenu(fileName = "PlayerBaseStats", menuName = "Scriptable Objects/Player Base Stats")]
public class PlayerBaseStats : ScriptableObject
{
    public float moveSpeed = 5f;
    public float iFrameDuration = 1f;
    public float maxHealth = 5f;
    public float knockbackResistance = 1f;
}
