using UnityEngine;
using UnityEngine.SceneManagement;

public class Ender : MonoBehaviour
{
    private readonly string _menuScene = "Menu";

    public void End()
    {
        SceneManager.LoadScene(_menuScene);
    }
}
