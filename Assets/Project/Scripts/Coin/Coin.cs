using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class Coin : MonoBehaviour
{
    [SerializeField] private float _spreadX;
    [SerializeField] private float _spreadY;

    public event Action<Coin> Taked;

    private void Start()
    {
        ChangePosition();
    }

    public void Take()
    {
        Taked?.Invoke(this);

        ChangePosition();
    }

    private void ChangePosition()
    {
        transform.position = new Vector3(
            Random.Range(-_spreadX, _spreadX), 
            Random.Range(-_spreadY, _spreadY), 
            0
        );
    }
}
