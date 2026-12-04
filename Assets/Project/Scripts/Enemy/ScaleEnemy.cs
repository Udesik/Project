using UnityEngine;
using System.Collections;

public class ScaleEnemy : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] [Range(1, 100)] private int _chanceUpScale;
    [SerializeField] private float _distanceUpScale;
    [SerializeField] private float _minScale;
    [SerializeField] private float _maxScale;

    private int _direction = 1;
    private Vector3 _followScale;

    private void Awake()
    {
        _followScale = transform.localScale;
    }

    public void Setup(float speed, float minScale, float maxScale, float distanceUpScale, int chanceUpScale)
    {
        _speed = Mathf.Max(0f, speed);
        _minScale = Mathf.Max(0.01f, minScale);
        _maxScale = Mathf.Max(_minScale, maxScale);
        _distanceUpScale = Mathf.Max(0f, distanceUpScale);
        _chanceUpScale = Mathf.Clamp(chanceUpScale, 1, 100);
    }

    private void FixedUpdate()
    {
        if (Vector3.Distance(transform.localScale, _followScale) <= 0.01f)
        {
            ChooseNextScale();
        }

        transform.localScale = Vector3.MoveTowards(transform.localScale, _followScale, _speed * Time.deltaTime);
    }

    private void ChooseNextScale()
    {
        float currentScale = transform.localScale.x;

        if (currentScale <= _minScale)
        {
            _direction = 1;
        }
        else if (currentScale >= _maxScale)
        {
            _direction = -1;
        }
        else
        {
            _direction = Random.Range(0f, 100f) < _chanceUpScale ? 1 : -1;
        }

        float nextScale = currentScale + Random.Range(1f, _distanceUpScale) * _direction;
        nextScale = Mathf.Clamp(nextScale, _minScale, _maxScale);

        _followScale = new Vector3(nextScale, nextScale, 1f);
    }
}
