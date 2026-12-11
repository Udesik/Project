using UnityEngine;
using UnityEngine.SceneManagement;

public class Starter : MonoBehaviour
{
    private readonly string _gameScene = "Game";

    public void OnClicked()
    {
        SceneManager.LoadScene(_gameScene);
    }
}
