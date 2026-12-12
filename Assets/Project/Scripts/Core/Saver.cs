using UnityEngine;

public class Saver : MonoBehaviour
{
    private readonly string _coinText = "coins";
    private readonly string _timeText = "time";

    [SerializeField] private WaveTimer _waveTimer;
    [SerializeField] private CoinTaker _coinTaker;

    public void Save()
    {
        PlayerPrefs.SetInt(_coinText, _coinTaker.CountCoins);
        PlayerPrefs.SetInt(_timeText, _waveTimer.Time);
        PlayerPrefs.Save();
    }
}
