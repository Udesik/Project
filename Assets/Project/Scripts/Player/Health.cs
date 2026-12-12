using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth;

    private int _health;

    public event Action Died;
    public event Action<int, int> Changed;

    private void Awake()
    {
        if (_maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        _health = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        _health -= damage;

        if (_health <= 0) 
        {
            Died?.Invoke();
            Changed?.Invoke(0, _maxHealth);
        }
        else
        {
            Changed?.Invoke(_health, _maxHealth);
        }
    }
}
