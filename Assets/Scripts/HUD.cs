using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Cập nhật điểm (TextMeshPro) và thanh máu (Image Filled) mỗi frame
public class HUD : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Image healthFill;   // Image Type = Filled, Fill Method = Horizontal

    void Update()
    {
        if (GameManager.Instance == null) return;
        scoreText.text = "Score: " + GameManager.Instance.Score;
        healthFill.fillAmount = GameManager.Instance.HealthRatio;
    }
}
