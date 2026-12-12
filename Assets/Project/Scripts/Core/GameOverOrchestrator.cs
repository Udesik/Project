using UnityEngine;

public class GameOverOrchestrator : MonoBehaviour
{
    [SerializeField] private Health _player;
    [SerializeField] private Saver _saver;
    [SerializeField] private Ender _ender;

    private void OnEnable()
    {
        _player.Died += GameOver;
    }

    private void OnDisable()
    {
        _player.Died -= GameOver;
    }

    private void GameOver()
    {
        _saver.Save();
        _ender.End();
    }
}
