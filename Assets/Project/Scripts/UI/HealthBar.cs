using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textBar;
    [SerializeField] private Health _health;

    private void Awake()
    {
        if (_textBar == null)
        {
            throw new NullReferenceException();
        }

        if (_health == null)
        {
            throw new NullReferenceException();
        }
    }

    private void OnEnable()
    {
        _health.Changed += SetBar;
    }

    private void OnDisable()
    {
        _health.Changed -= SetBar;       
    }

    private void SetBar(int newHealth, int maxHealth)
    {
        _textBar.text = $"{newHealth}/{maxHealth}";
    }
}
