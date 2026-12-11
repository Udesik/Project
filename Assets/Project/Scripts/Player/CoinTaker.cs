using UnityEngine;
using System;

public class CoinTaker : MonoBehaviour
{
    private const string CoinTag = "Coin";
    
    private int _count;

    public event Action<int> CoinTaked;
    public int CountCoins => _count;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == CoinTag)
        {
            collision.gameObject.GetComponent<Coin>().Take();
            _count++;

            CoinTaked?.Invoke(_count);
        }
    }
}
