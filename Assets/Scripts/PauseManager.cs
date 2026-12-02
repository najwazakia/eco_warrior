using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    [Header("Pause UI")]
    public GameObject pausePanel;

    private bool isPaused = false;

    private void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        isPaused = false;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    private void Update()
    {
        // Pause hanya menggunakan tombol ESC
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Jangan bisa pause sebelum misi dimulai.
            if (GameManager.Instance != null &&
                !GameManager.Instance.missionStarted)
            {
                return;
            }

            // Jangan bisa pause setelah game selesai.
            if (GameManager.Instance != null &&
                GameManager.Instance.currentState != GameManager.GameState.Playing)
            {
                return;
            }

            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (isPaused)
            return;

        // Jangan pause jika game sudah selesai.
        if (GameManager.Instance != null &&
            GameManager.Instance.currentState != GameManager.GameState.Playing)
        {
            return;
        }

        isPaused = true;

        // Hentikan waktu Unity.
        Time.timeScale = 0f;

        // Hentikan timer game.
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.StopTimer();
        }

        // Tampilkan pause panel.
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        // Bebaskan kursor supaya tombol Resume/Main Menu bisa diklik.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;

        // Jalankan kembali waktu Unity.
        Time.timeScale = 1f;

        // Jalankan kembali timer.
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.StartTimer();
        }

        // Sembunyikan pause panel.
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        // Kunci kembali kursor untuk gameplay.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void MainMenu()
    {
        // Pastikan time scale normal sebelum pindah scene.
        Time.timeScale = 1f;

        isPaused = false;

        // Pastikan kursor bebas di Main Menu.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Manual menggunakan scene bernama MainMenu.
        SceneManager.LoadScene("MainMenu");
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}