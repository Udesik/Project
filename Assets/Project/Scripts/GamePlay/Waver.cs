using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waver : MonoBehaviour
{
    [SerializeField] List<WaveConfig> _waveConfigs;
    [SerializeField] private WaveSpawner _waveSpawner;
    [SerializeField] private WaveScaler _waveScaler;

    private Dictionary<Enemy, EnemyConfig> _enemies = new Dictionary<Enemy, EnemyConfig>();
    private float _currentDifficult = 1f;
    private int _currentTime;

    public event Action<int> TimerStarting;

    private void Start()
    {
        StartCoroutine(GenerateWave());
    }

    private IEnumerator GenerateWave()
    {
        for (int i = 0; i < _waveConfigs.Count; i++)
        {
            WaveConfig waveConfig = _waveConfigs[i];

            foreach (var (enemy, config) in _waveSpawner.Spawn(waveConfig.CountAddEnemies, waveConfig.ApprovedEnemyConfigs))
            {
                if (enemy != null)
                {
                    _enemies[enemy] = config;
                }
            }

            if (_currentDifficult != waveConfig.DifficultyMultiplier)
            {
                _enemies = _waveScaler.Scale(waveConfig.DifficultyMultiplier, _enemies);
            }

            _currentTime = waveConfig.Time;
            _currentDifficult = waveConfig.DifficultyMultiplier;
            TimerStarting?.Invoke(_currentTime);

            Debug.Log(_enemies.Count);

            yield return new WaitForSeconds(_currentTime);
        }

        TimerStarting?.Invoke(1000);
    }
}
