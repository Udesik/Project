using System.Collections;
using UnityEngine;

public class MovementEnemyCircle : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _delay = 7f;

    private Rigidbody2D _rb;
    private Coroutine _changeRoutine;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        SetRandomDirection();
        RestartRoutine();
    }

    private void OnDisable()
    {
        if (_changeRoutine != null)
        {
            StopCoroutine(_changeRoutine);
            _changeRoutine = null;
        }
    }

    public void Setup(float speed, float delay)
    {
        _speed = speed;
        _delay = Mathf.Max(0.1f, delay);

        if (isActiveAndEnabled)
        {
            SetRandomDirection();
            RestartRoutine();
        }
    }

    private void FixedUpdate()
    {
        if (_rb == null)
        {
            return;
        }

        if (_rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            _rb.linearVelocity = _rb.linearVelocity.normalized * _speed;
        }
    }

    private void SetRandomDirection()
    {
        if (_rb == null)
        {
            return;
        }

        Vector2 direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;

        if (direction == Vector2.zero)
        {
            direction = Vector2.right;
        }

        _rb.linearVelocity = direction * _speed;
    }

    private void RestartRoutine()
    {
        if (_changeRoutine != null)
        {
            StopCoroutine(_changeRoutine);
        }

        _changeRoutine = StartCoroutine(ChangeDirectionRoutine());
    }

    private IEnumerator ChangeDirectionRoutine()
    {
        var wait = new WaitForSeconds(_delay);

        while (enabled)
        {
            yield return wait;
            
            SetRandomDirection();
        }
    }
}
