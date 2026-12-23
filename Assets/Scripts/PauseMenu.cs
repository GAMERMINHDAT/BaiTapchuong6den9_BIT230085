using UnityEngine;
using UnityEngine.SceneManagement;

// Bảng Pause ở scene Game: Esc để bật/tắt, có Save và Quit
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    private bool paused;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Toggle();
    }

    public void Toggle()
    {
        paused = !paused;
        panel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    public void SaveGame() => GameManager.Instance.SaveGame();

    public void Quit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
