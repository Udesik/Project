using UnityEngine;

[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Project/Enemy Config")]
public class EnemyConfig : ScriptableObject
{
    [Header("Prefab")]
    [SerializeField] private Enemy _prefab;

    [Header("Base Stats")]
    [Min(0f)] [SerializeField] private float _moveSpeed = 3f;
    [Min(0)] [SerializeField] private int _damage = 10;

    [Header("MovementEnemyCircle")]
    [Min(0.1f)] [SerializeField] private float _directionChangeDelay = 7f;

    [Header("MovementEnemyCube")]
    [Min(0f)] [SerializeField] private float _errorPositionX = 3.5f;
    [Min(0f)] [SerializeField] private float _errorPositionY = 3.5f;

    [Header("ScaleEnemy")]
    [Min(0f)] [SerializeField] private float _scaleSpeed = 2f;
    [Min(0.01f)] [SerializeField] private float _minScale = 1f;
    [Min(0.01f)] [SerializeField] private float _maxScale = 2f;
    [Min(0f)] [SerializeField] private float _maxScaleDistance = 2f;
    [Range(1, 100)] [SerializeField] private int _scaleUpChance = 50;

    public Enemy Prefab => _prefab;

    public EnemyStats CreateStats(float difficultyMultiplier = 1f)
    {
        difficultyMultiplier = Mathf.Max(0.1f, difficultyMultiplier);

        return new EnemyStats(
            moveSpeed: _moveSpeed * difficultyMultiplier,
            damage: Mathf.Max(1, Mathf.RoundToInt(_damage * difficultyMultiplier)),
            errorPositionX: _errorPositionX,
            errorPositionY: _errorPositionY,
            directionChangeDelay: Mathf.Max(0.1f, _directionChangeDelay / difficultyMultiplier),
            scaleSpeed: _scaleSpeed * difficultyMultiplier,
            minScale: _minScale,
            maxScale: Mathf.Max(_minScale, _maxScale * difficultyMultiplier),
            maxScaleDistance: _maxScaleDistance * difficultyMultiplier,
            scaleUpChance: _scaleUpChance
        );
    }
}
