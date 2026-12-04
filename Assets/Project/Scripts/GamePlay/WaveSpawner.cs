using System.Collections.Generic;
using Mono.Cecil.Cil;
using UnityEngine;
using Random = UnityEngine.Random;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private float _spawnRangeX;
    [SerializeField] private float _spawnRangeY;
    [SerializeField] private Player _player;

    public Dictionary<Enemy, EnemyConfig> Spawn(int count, List<EnemyConfig> configs)
    {
        Dictionary<Enemy, EnemyConfig> enemies = new Dictionary<Enemy, EnemyConfig>();

        for ( int i = 0; i < count; i++)
        {
            EnemyConfig config = configs[Random.Range(0, configs.Count)];
            EnemyStats stats = config.CreateStats(1f);

            Enemy enemy = Instantiate(config.Prefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
            enemy.Initialize(stats, _player.transform);
            enemy.transform.position = GeneratePosition();

            enemies.Add(enemy, config);
        }

        return enemies;
    }

    private Vector3 GeneratePosition()
    {
        Vector3 position = new Vector3(
            Random.Range(-_spawnRangeX, _spawnRangeX),
            Random.Range(-_spawnRangeY, _spawnRangeY),
            0
        );

        return position;
    }
}
