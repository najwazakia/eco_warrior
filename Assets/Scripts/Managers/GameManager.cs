using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState { Playing, Paused, MissionCompleted, TimeUp }
    public GameState currentState;

    public int totalTrashInLevel = 9; // Jumlah target sampah di level[cite: 18, 22]
    public int sortedTrashCount = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        currentState = GameState.Playing;
        Time.timeScale = 1f;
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

            if (sortedTrashCount >= totalTrashInLevel)
            {
                TriggerMissionCompleted();
            }
        }
        else
        {
            ScoreManager.Instance.AddWrongSort();
        }
    }

    public void TriggerMissionCompleted()
    {
        currentState = GameState.MissionCompleted;
        ScoreManager.Instance.AddCompletionBonus();
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("MISI SELESAI! Fakta Edukasi: " + EducationManager.Instance.GetRandomEducationalFact());
    }

    public void TriggerTimeUp()
    {
        currentState = GameState.TimeUp;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Debug.Log("WAKTU HABIS!");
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
}