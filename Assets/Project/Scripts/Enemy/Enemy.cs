using UnityEngine;
using System;

[DisallowMultipleComponent]
public class Enemy : MonoBehaviour
{
    private Attacker _attacker;
    private MovementEnemy _movementEnemy;
    private MovementEnemyCircle _movementEnemyCircle;
    private ScaleEnemy _scaleEnemy;

    public EnemyStats Stats { get; private set; }
    public Transform Target { get; private set; }
    public bool IsInitialized { get; private set; }

    public event Action<Enemy> Died;

    private void Awake()
    {
        CacheComponents();
    }

    public void Initialize(EnemyStats stats, Transform target)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        CacheComponents();

        Stats = stats;
        Target = target;
        IsInitialized = true;

        if (_attacker != null)
        {
            _attacker.SetDamage(Stats.Damage);
        }
        if (_movementEnemy != null)
        {
            _movementEnemy.Setup(
                Stats.MoveSpeed, 
                target, 
                Stats.ErrorPositionX, 
                Stats.ErrorPositionY
            );
        }
        if (_movementEnemyCircle != null)
        {
            _movementEnemyCircle.Setup(
                Stats.MoveSpeed, 
                Stats.DirectionChangeDelay
            );
        }
        if (_scaleEnemy != null)
        {
            _scaleEnemy.Setup(
                Stats.ScaleSpeed,
                Stats.MinScale,
                Stats.MaxScale,
                Stats.MaxScaleDistance,
                Stats.ScaleUpChance
            );
        }
    }

    private void CacheComponents()
    {
        if (_attacker == null) _attacker = GetComponent<Attacker>();
        if (_movementEnemy == null) _movementEnemy = GetComponent<MovementEnemy>();
        if (_movementEnemyCircle == null) _movementEnemyCircle = GetComponent<MovementEnemyCircle>();
        if (_scaleEnemy == null) _scaleEnemy = GetComponent<ScaleEnemy>();
    }

    public void Die()
    {
        Died?.Invoke(this);
    }
}