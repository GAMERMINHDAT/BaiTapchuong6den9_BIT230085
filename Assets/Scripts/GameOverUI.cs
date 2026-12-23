using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Hiển thị điểm vừa đạt và điểm cao nhất ở scene GameOver
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    void Start()
    {
        scoreText.text = "Điểm: " + GameSession.LastScore;
        highScoreText.text = "Cao nhất: " + ScoreStorage.GetHighScore();
    }

    public void BackToMenu() => SceneManager.LoadScene("MainMenu");
}
