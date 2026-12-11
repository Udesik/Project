using System;
using System.Collections;
using UnityEngine;

public class WaveTimer : MonoBehaviour
{
    [SerializeField] private Waver _waver;
    [SerializeField] private int _delay = 1;

    private int _waveTime;
    private int _time;

    public event Action<float, float> Ticked;
    public int Time => _time;

    private void OnEnable()
    {
        _waver.TimerStarting += StartTimer;
    }

    private void OnDisable()
    {
        _waver.TimerStarting -= StartTimer;
    }

    private void StartTimer(int time)
    {
        _waveTime = time;
        StartCoroutine(Timer());
    }

    private IEnumerator Timer()
    {
        var delay = new WaitForSeconds(_delay);

        for (int i = _waveTime; i > 0; i--)
        {
            Ticked?.Invoke(i, _waveTime);
            _time++;

            yield return delay;
        }
    }
}
