using UnityEngine;
using UnityEngine.SceneManagement;

// Gắn vào các Button ở scene MainMenu
public class MenuController : MonoBehaviour
{
    public void PlayNew()
    {
        GameSession.ContinueRequested = false;
        SceneManager.LoadScene("Game");
    }

    public void Continue()
    {
        GameSession.ContinueRequested = true;
        SceneManager.LoadScene("Game");
    }

    public void Quit() => Application.Quit();
}
