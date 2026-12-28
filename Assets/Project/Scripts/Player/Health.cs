using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] private int _maxHealth;
    [SerializeField] private AudioClip _soundDamaged;

    private int _health;

    public event Action Died;
    public event Action<int, int> Changed;

    private AudioSource _audioSource;

    private void Awake()
    {
        if (_maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        if (TryGetComponent(out AudioSource audioSource) == false)
        {
            throw new InvalidOperationException();
        }
        else
        {
            _audioSource = audioSource;
        }

        _health = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        _health -= damage;
        PlaySound();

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

    private void PlaySound()
    {
        if (_soundDamaged != null && _audioSource != null)
        {
            _audioSource.PlayOneShot(_soundDamaged);
        }
    }
}
