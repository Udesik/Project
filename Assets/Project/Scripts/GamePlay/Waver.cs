using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waver : MonoBehaviour
{
    [SerializeField] List<EnemyConfig> _enemyConfigs;
    [SerializeField] List<WaveConfig> _waveConfigs;
    [SerializeField] private WaveSpawner _waveSpawner;

    private Dictionary<Enemy, EnemyConfig> _enemies = new Dictionary<Enemy, EnemyConfig>();
    private int _currentWave = 0;
    private float _currentDifficult = 1f;
    private int _currentTime;

    public event Action<int> TimerStarting;

    private void Start()
    {
        StartCoroutine(GenerateWave());
    }

    private IEnumerator GenerateWave()
    {
        WaveConfig waveConfig = _waveConfigs[_currentWave];

        foreach (var (enemy, config) in _waveSpawner.Spawn(waveConfig.CountAddEnemies, _enemyConfigs))
        {
            if (enemy != null)
            {
                _enemies[enemy] = config;
            }
        }

        _currentTime = waveConfig.Time;
        TimerStarting?.Invoke(_currentTime);

        Debug.Log(_enemies.Count);

        yield return new WaitForSeconds(_currentTime);
    }

    
}
