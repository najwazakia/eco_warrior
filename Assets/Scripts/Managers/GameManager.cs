using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState { Playing, Won, Lost }
    public GameState currentState = GameState.Playing;

    [Header("Target Misi Level")]
    public int totalTrashInScene = 15;
    public int minScoreToWin = 100;
    public int completionBonus = 0;

    [Header("Statistik Progres")]
    public int sortedTrashCount = 0;
    public int correctCount = 0;
    public int wrongCount = 0;

    [Header("UI Layar Hasil (Win / Lose)")]
    public GameObject winPanel;
    public GameObject losePanel;
    public TMP_Text winFinalScoreText;
    public TMP_Text loseFinalScoreText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        currentState = GameState.Playing;
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    public void RegisterSortedTrash(bool isCorrect)
    {
        if (currentState != GameState.Playing) return;

        sortedTrashCount++;

        if (isCorrect)
        {
            correctCount++;
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.AddScore(10);
        }
        else
        {
            wrongCount++;
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.SubtractScore(5);
        }

        if (sortedTrashCount >= totalTrashInScene)
        {
            EndGame();
        }
    }

    public void EndGame()
    {
        if (currentState != GameState.Playing) return;

        if (sortedTrashCount >= totalTrashInScene && completionBonus > 0 && ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(completionBonus);
        }

        int finalScore = ScoreManager.Instance != null ? ScoreManager.Instance.currentScore : 0;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (finalScore >= minScoreToWin)
        {
            currentState = GameState.Won;
            if (winPanel != null) winPanel.SetActive(true);
            if (winFinalScoreText != null)
                winFinalScoreText.text = $"MENANG! Benar: {correctCount}/{totalTrashInScene} | Skor Akhir: {finalScore}";
        }
        else
        {
            currentState = GameState.Lost;
            if (losePanel != null) losePanel.SetActive(true);
            if (loseFinalScoreText != null)
                loseFinalScoreText.text = $"KALAH! Benar: {correctCount}/{totalTrashInScene} | Skor Akhir: {finalScore} (Minimal 100)";
        }

        if (EducationManager.Instance != null)
        {
                EducationManager.Instance.ShowEducationSummary(
                    currentState == GameState.Won,
                    correctCount,
                    totalTrashInScene);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}