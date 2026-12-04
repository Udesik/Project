using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class TimeBar : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private float _speed;
    [SerializeField] private WaveTimer _waveTimer;

    private Coroutine _updateCoroutine;

    private void OnEnable()
    {
        _waveTimer.Ticked += OnValueChanged;
    }

    private void OnDisable()
    {
        _waveTimer.Ticked -= OnValueChanged;
    }

    private void OnValueChanged(float current, float max)
    {
        float target = current / max;

        if (_updateCoroutine != null)
        {
            StopCoroutine(_updateCoroutine);
        }

        _updateCoroutine = StartCoroutine(SmoothUpdate(target));
        _text.text = $"{current}/{max}";
    }

    private IEnumerator SmoothUpdate(float targetValue)
    {
        while (!Mathf.Approximately(_slider.value, targetValue))
        {
            _slider.value = Mathf.MoveTowards(_slider.value, targetValue, _speed * Time.deltaTime);

            yield return null;
        }
    }
}
