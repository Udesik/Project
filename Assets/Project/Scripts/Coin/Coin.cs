using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class Coin : MonoBehaviour
{
    [SerializeField] private float _spreadX;
    [SerializeField] private float _spreadY;

    [SerializeField] private AudioClip _sound = null;

    public event Action<Coin> Taked;

    private void Start()
    {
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
        AudioSource source = GetComponent<AudioSource>();

        if (source != null && _sound != null)
        {
            source.PlayOneShot(_sound);
            Debug.Log("df");
        }
    }
}
