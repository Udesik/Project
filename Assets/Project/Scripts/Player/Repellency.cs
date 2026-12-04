using System.Collections;
using UnityEngine;

public class Repellency : MonoBehaviour
{
    [SerializeField] private float _force = 10f;
    [SerializeField] private float _knockbackDuration = 0.2f;

    private Rigidbody2D _rb;
    private Movement _movement;
    private Coroutine _knockbackCoroutine;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _movement = GetComponent<Movement>();
    }

    public void Push(Vector3 attackerPosition)
    {
        if (_knockbackCoroutine != null)
        {
            StopCoroutine(_knockbackCoroutine);
        }
        
        _knockbackCoroutine = StartCoroutine(KnockbackRoutine(attackerPosition));
    }

    private IEnumerator KnockbackRoutine(Vector3 attackerPosition)
    {
        if (_movement != null) _movement.IsKnockedBack = true;

        Vector2 direction = ((Vector2)transform.position - (Vector2)attackerPosition).normalized;

        _rb.linearVelocity = Vector2.zero;
        _rb.AddForce(direction * _force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(_knockbackDuration);

        _rb.linearVelocity = Vector2.zero;
        
        if (_movement != null) _movement.IsKnockedBack = false;
    }
}
