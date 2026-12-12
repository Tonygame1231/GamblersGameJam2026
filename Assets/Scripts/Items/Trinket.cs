using UnityEngine;

[CreateAssetMenu(fileName = "Trinket", menuName = "Items/Trinket")]
public class Trinket : ScriptableObject
{
    [SerializeField] public string trinketName;
    [SerializeField] public Sprite icon;

    [SerializeField] public float modifyMoveSpeed;
    [SerializeField] public float modifyIFrameDurarion;
    [SerializeField] public float modifyMaxHealth;
    [SerializeField] public float modifyKnockbackResistance;
}
