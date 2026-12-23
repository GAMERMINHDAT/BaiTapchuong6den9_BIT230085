using UnityEngine;
using UnityEngine.SceneManagement;

// Quản lý điểm, máu, lưu/nạp game và chuyển sang màn GameOver
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int maxHealth = 5;

    public int Score { get; private set; }
    public int Health { get; private set; }
    public float HealthRatio => (float)Health / maxHealth;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Nếu người chơi chọn Continue thì nạp lại dữ liệu đã lưu
        if (GameSession.ContinueRequested)
        {
            GameSession.ContinueRequested = false;
            SaveData data = SaveManager.Load();
            if (data != null)
            {
                Score = data.score;
                Health = data.health;
                return;
            }
        }
        Health = maxHealth;
    }

    public void AddScore(int amount) => Score += amount;

    public void TakeDamage(int amount)
    {
        Health = Mathf.Max(0, Health - amount);
        if (Health == 0) EndGame();
    }

    public void SaveGame()
    {
        SaveData data = new SaveData { score = Score, health = Health };
        SaveManager.Save(data);
    }

    void EndGame()
    {
        ScoreStorage.TrySetHighScore(Score);   // lưu điểm cao bằng PlayerPrefs
        GameSession.LastScore = Score;         // truyền điểm sang scene GameOver
        SceneManager.LoadScene("GameOver");
    }
}
