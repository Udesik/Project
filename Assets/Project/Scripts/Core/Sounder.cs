using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Sounder : MonoBehaviour
{
    [SerializeField] private AudioClip _backgroundSound;
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        _audioSource.clip = _backgroundSound;
        _audioSource.loop = true;
    }

    private void Start()
    {
        _audioSource.Play();
    }
}
