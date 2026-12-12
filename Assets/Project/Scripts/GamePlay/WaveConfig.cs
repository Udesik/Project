using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Wave1Config", menuName = "Project/Wave Config")]
public class WaveConfig : ScriptableObject
{
    [Header("Enemy")]
    [Min(0)] [SerializeField] private int _countAddEnemies;
    [SerializeField] private List<EnemyConfig> _approvedEnemyConfigs;
    [Min(0f)] [SerializeField] private float _difficultyMultiplier;

    [Header("Time")]
    [Min(1f)] [SerializeField] private int _time;

    public int CountAddEnemies => _countAddEnemies;
    public List<EnemyConfig> ApprovedEnemyConfigs => _approvedEnemyConfigs;
    public float DifficultyMultiplier => _difficultyMultiplier;
    public int Time => _time;
}
