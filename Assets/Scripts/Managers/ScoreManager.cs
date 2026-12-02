using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("Score Settings")]
    public int currentScore = 0;

    [Header("UI Reference")]
    public TMP_Text scoreText;

    [Tooltip("Format teks skor. {0} = nilai skor. HUD memakai ikon koin, jadi cukup angka.")]
    public string scoreFormat = "{0}";

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateScoreUI();
    }

    public void SubtractScore(int amount)
    {
        currentScore = Mathf.Max(0, currentScore - amount);
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = string.Format(scoreFormat, currentScore);
    }
}