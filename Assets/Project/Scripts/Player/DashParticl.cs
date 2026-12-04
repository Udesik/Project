using UnityEngine;
using System.Collections;

public class DashParticl : MonoBehaviour
{
    [SerializeField] private Transform _folowPoint;
    [SerializeField] private Dash _dash;

    [SerializeField] [Range(0f, 100f)] private float _speed;
    [SerializeField] [Range(0f, 100f)] private int _countTick;
    [SerializeField] [Range(0f, 50f)] private float _coolDown;

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        _dash.Dashed += GoRecharge;
    }

    private void OnDisable()
    {
        _dash.Dashed -= GoRecharge;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _folowPoint.position, _speed * Time.deltaTime);   
    }

    private void GoRecharge()
    {
        StartCoroutine(CoolDown());
    }

    private IEnumerator CoolDown()
    {
        var delay = new WaitForSeconds(_coolDown / _countTick);

        for (int i = 0; i < _countTick; i++)
        {
            if (i % 2 == 0)
            {
                _spriteRenderer.color = Color.red;
            }
            else
            {
                _spriteRenderer.color = Color.black;
            }

            yield return delay;
        }

        _spriteRenderer.color = Color.white;
    }
}
