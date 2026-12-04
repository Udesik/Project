using UnityEngine;
using System;
using UnityEngine.EventSystems;

[Serializable]
public struct EnemyStats
{
    public float MoveSpeed;
    public int Damage;

    public float DirectionChangeDelay;

    public float ErrorPositionX;
    public float ErrorPositionY;

    public float ScaleSpeed;
    public float MinScale;
    public float MaxScale;
    public float MaxScaleDistance;
    public int ScaleUpChance;

    public EnemyStats(float moveSpeed, 
        int damage, 
        float directionChangeDelay,
        float errorPositionX,
        float errorPositionY,
        float scaleSpeed = 0f,
        float minScale = 1f,
        float maxScale = 1f,
        float maxScaleDistance = 0f,
        int scaleUpChance = 0)
    {
        MoveSpeed = moveSpeed;
        Damage = damage;
        ErrorPositionX = errorPositionX;
        ErrorPositionY = errorPositionY;
        DirectionChangeDelay = directionChangeDelay;
        ScaleSpeed = scaleSpeed;
        MinScale = minScale;
        MaxScale = maxScale;
        MaxScaleDistance = maxScaleDistance;
        ScaleUpChance = scaleUpChance;
    }
}