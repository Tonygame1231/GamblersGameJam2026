using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TrinketDrop : System.Object
{
    [SerializeField] public Trinket dropTrinket;
    [SerializeField] public float dropProbability;
}


public class EnemyLoot : MonoBehaviour
{
    [SerializeField] public GameObject trinketObject;
    [SerializeField] public List<TrinketDrop> trinketPool = new();
}
