using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private Transform spawnPointHolder;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int wavesAmount = 11;
    [SerializeField] private float waveEnemyMultiplier = 1.6f;
    [SerializeField] private int firstWaveEnemyAmount = 6;

    [SerializeField] private List<GameObject> enemies = new();

    private readonly List<Transform> spawnPoints = new();
    protected int currentWave = 0;

    private void Start()
    {
        if (spawnPointHolder == null)
        {
            return;
        }

        foreach (Transform child in spawnPointHolder)
        {
            spawnPoints.Add(child);
        }
    }

    private void Update()
    {
        enemies.RemoveAll(enemy => enemy == null);

        if (enemies.Count == 0 && currentWave < wavesAmount && spawnPoints.Count > 0)
        {
            currentWave += 1;

            int targetEnemyCount = Mathf.CeilToInt(firstWaveEnemyAmount * waveEnemyMultiplier * currentWave);

            while (enemies.Count < targetEnemyCount)
            {
                Transform chosenSpawn = spawnPoints[Random.Range(0, spawnPoints.Count)];
                GameObject enemy = Instantiate(enemyPrefab, chosenSpawn.position, chosenSpawn.rotation);
                enemies.Add(enemy);
            }
        }
    }
}