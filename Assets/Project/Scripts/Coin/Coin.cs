using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class Coin : MonoBehaviour
{
    [SerializeField] private float _spreadX;
    [SerializeField] private float _spreadY;

    [SerializeField] private AudioClip _sound = null;

    public event Action<Coin> Taked;

    private AudioSource _audioSource;

    private void Start()
    {
        if (TryGetComponent(out AudioSource audioSource) == false)
        {
            throw new InvalidOperationException();
        }
        else
        {
            _audioSource = audioSource;
        }

        ChangePosition();
    }

    public void Take()
    {
        Taked?.Invoke(this);

        PlaySound();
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

    private void PlaySound()
    {
        if (_audioSource != null && _sound != null)
        {
            _audioSource.PlayOneShot(_sound);
        }
    }
}
