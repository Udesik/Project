using UnityEngine;
using UnityEngine.SceneManagement;

public class Ender : MonoBehaviour
{
    private readonly string _menuScene = "Menu";

    [SerializeField] private Health _player;

    private void OnEnable()
    {
        _player.Died += End;
    }

    private void OnDisable()
    {
        _player.Died -= End;
    }

    private void End()
    {
        SceneManager.LoadScene(_menuScene);
    }
}
