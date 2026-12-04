using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;

public class MovementEnemy : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private float _speed;
    [SerializeField] private float _errorPositionX;
    [SerializeField] private float _errorPositionY;

    private Vector3 _followPosition;
    private Transform _target;

    private void Awake()
    {
        _followPosition = transform.position;

        if (_player != null)
        {
            _target = _player.transform;
            SetNewFollowPosition();
        }
    }

    public void Setup(float speed, Transform target, float errorPositionX, float errorPositionY)
    {
        _speed = speed;
        _target = target;
        _followPosition = transform.position;
        _errorPositionX = errorPositionX;
        _errorPositionY = errorPositionY;

        SetNewFollowPosition();
    }

    private void FixedUpdate()
    {
        if (_target == null) return;

        // Проверяем достижение точки через квадрат расстояния (надежнее, чем != для Vector3)
        if ((transform.position - _followPosition).sqrMagnitude > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, 
                _followPosition, 
                _speed * Time.fixedDeltaTime // В FixedUpdate используем fixedDeltaTime
            );
        }
        else
        {
            SetNewFollowPosition();
        }
    }

    private void SetNewFollowPosition()
    {
        if (_target == null) return;

        float offsetX = Random.Range(-_errorPositionX, _errorPositionX);
        float offsetY = Random.Range(-_errorPositionY, _errorPositionY);
        _followPosition = _target.position + new Vector3(offsetX, offsetY, 0f);
    }
}
