using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState { Playing, Paused, Win, Lose }
    public GameState currentState;

    [Header("Pengaturan Misi & Syarat Menang")]
    public int totalTrashInLevel = 9;
    public int sortedTrashCount = 0;
    public int minimumScoreToWin = 10; // Syarat poin minimal untuk WIN

    [Header("UI Result Screen (Opsional - Nanti Diisi NZ)")]
    public GameObject resultPanel;
    public TMP_Text resultTitleText;
    public TMP_Text finalScoreText;
    public TMP_Text correctCountText;
    public TMP_Text wrongCountText;
    public TMP_Text accuracyText;
    public TMP_Text educationFactText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        currentState = GameState.Playing;
        Time.timeScale = 1f;
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == GameState.Playing) PauseGame();
            else if (currentState == GameState.Paused) ResumeGame();
        }
    }

    public void RegisterSortedTrash(bool isCorrect)
    {
        if (currentState != GameState.Playing) return;

        if (isCorrect)
        {
            ScoreManager.Instance.AddCorrectSort();
            sortedTrashCount++;

            // Jika semua sampah selesai dipilah, beri bonus lalu cek WIN/LOSE
            if (sortedTrashCount >= totalTrashInLevel)
            {
                ScoreManager.Instance.AddCompletionBonus();
                EvaluateEndGame();
            }
        }
        else
        {
            ScoreManager.Instance.AddWrongSort();
        }
    }

    // Dipanggil oleh TimerManager saat waktu habis
    public void TriggerTimeUp()
    {
        if (currentState != GameState.Playing) return;
        EvaluateEndGame();
    }

    // Mengecek poin akhir: >= 10 WIN, < 10 LOSE
    public void EvaluateEndGame()
    {
        int finalScore = ScoreManager.Instance.currentScore;

        if (finalScore >= minimumScoreToWin)
        {
            currentState = GameState.Win;
            ShowResultScreen("WIN - Misi Selesai!");
        }
        else
        {
            currentState = GameState.Lose;
            ShowResultScreen("LOSE - Poin Kurang dari 10!");
        }
    }

    private void ShowResultScreen(string title)
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        int finalScore = ScoreManager.Instance.currentScore;
        int benar = ScoreManager.Instance.correctCount;
        int salah = ScoreManager.Instance.wrongCount;
        int akurasi = Mathf.RoundToInt(ScoreManager.Instance.GetAccuracy());
        string fakta = EducationManager.Instance.GetRandomEducationalFact();

       Debug.Log($"=== {title} === | Skor: {finalScore} | Akurasi: {akurasi}% | FAKTA EDUKASI: {fakta}");

        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
            if (resultTitleText != null) resultTitleText.text = title;
            if (finalScoreText != null) finalScoreText.text = finalScore.ToString();
            if (correctCountText != null) correctCountText.text = benar.ToString();
            if (wrongCountText != null) wrongCountText.text = salah.ToString();
            if (accuracyText != null) accuracyText.text = akurasi + "%";
            if (educationFactText != null) educationFactText.text = fakta;
        }
    }

    public void PauseGame()
    {
        currentState = GameState.Paused;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        currentState = GameState.Playing;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReplayLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}