using System.Collections.Generic;
using UnityEngine;

public class WaveScaler : MonoBehaviour
{
    [SerializeField] private Transform _target;

    public Dictionary<Enemy, EnemyConfig> Scale(float difficultyMultiplier, Dictionary<Enemy, EnemyConfig> enemies)
    {
        foreach ( var (enemy, config) in enemies)
        {
            enemy.Initialize(config.CreateStats(difficultyMultiplier), _target);
        }

        return enemies;
    }
}
