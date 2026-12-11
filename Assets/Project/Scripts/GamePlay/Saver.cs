using UnityEngine;

public class Saver : MonoBehaviour
{
    private readonly string _coinText = "coins";
    private readonly string _timeText = "time";

    [SerializeField] private WaveTimer _waveTimer;
    [SerializeField] private CoinTaker _coinTaker;
    [SerializeField] private Health _player;

    private void OnEnable()
    {
        _player.Died += Save;
    }

    private void OnDisable()
    {
        _player.Died -= Save;
    }

    private void Save()
    {
        PlayerPrefs.SetInt(_coinText, _coinTaker.CountCoins);
        PlayerPrefs.SetInt(_timeText, _waveTimer.Time);
        PlayerPrefs.Save();
    }
}
