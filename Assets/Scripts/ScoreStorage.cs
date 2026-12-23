using UnityEngine;

// Lưu điểm cao bằng PlayerPrefs
public static class ScoreStorage
{
    private const string HighScoreKey = "HighScore";

    public static int GetHighScore() => PlayerPrefs.GetInt(HighScoreKey, 0);

    public static void TrySetHighScore(int score)
    {
        if (score > GetHighScore())
        {
            PlayerPrefs.SetInt(HighScoreKey, score);
            PlayerPrefs.Save();
        }
    }
}
