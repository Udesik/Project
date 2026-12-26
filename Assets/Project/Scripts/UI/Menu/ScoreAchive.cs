using UnityEngine;
using TMPro;
using UnityEngine.Rendering;

public class ScoreAchive : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private string _scoreKey = "Score";
    [SerializeField] private string _timeKey = "Time";

    private void Start()
    {
        _text.text = $"{PlayerPrefs.GetInt(_scoreKey)} монет за {PlayerPrefs.GetInt(_timeKey)} сек.";
    }
}
