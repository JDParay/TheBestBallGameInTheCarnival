using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public int score;
    public int pinsHit;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        pinsHit++;

        UpdateScoreUI();

        if (pinsHit >= 10)
            WinGame();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Current Score:\n" + score.ToString();
        }
    }

    void WinGame()
    {
        Debug.Log("🎳 STRIKE! 100 POINTS!");
    }
}