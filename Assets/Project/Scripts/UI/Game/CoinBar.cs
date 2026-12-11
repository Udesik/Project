using UnityEngine;
using TMPro;
using System;
using Unity.VisualScripting;

public class CoinBar : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textBar;
    [SerializeField] private CoinTaker _taker;

    private void Awake()
    {
        if (_textBar == null)
        {
            throw new NullReferenceException();
        }

        if (_taker == null)
        {
            throw new NullReferenceException();
        }
    }

    private void OnEnable()
    {
        _taker.CoinTaked += Change;
    }

    private void OnDisable()
    {
        _taker.CoinTaked -= Change;
    }

    private void Change(int count)
    {
        _textBar.text = count.ToString();
    }
}
