using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        Playing,
        Won,
        Lost
    }

    [Header("Game State")]
    public GameState currentState = GameState.Playing;

    [Header("Target Misi Level")]
    public int totalTrashInScene = 15;
    public int minScoreToWin = 100;
    public int completionBonus = 0;

    [Header("Statistik Progres")]
    public int sortedTrashCount = 0;
    public int correctCount = 0;
    public int wrongCount = 0;

    [Header("Status Misi")]
    public bool missionStarted = false;

    [Header("UI Layar Hasil (Win / Lose)")]
    public GameObject winPanel;
    public GameObject losePanel;

    public TMP_Text winFinalScoreText;
    public TMP_Text loseFinalScoreText;

    [Header("UI Detail Layar Menang (opsional)")]
    [Tooltip("Teks angka koin/skor akhir pada panel MissionAccomplished.")]
    public TMP_Text winCoinScoreText;

    [Tooltip("Teks sisa waktu (MM:SS) pada panel MissionAccomplished.")]
    public TMP_Text winRemainingTimeText;

    [Header("Pengaturan Otomatis")]
    [Tooltip("Hitung totalTrashInScene dari jumlah TrashItem di scene saat Start.")]
    public bool autoCountTrashInScene = true;

    // =========================================================
    // CEK APAKAH GAMEPLAY SEDANG AKTIF
    // =========================================================

    public bool IsGameplayActive =>
        missionStarted &&
        currentState == GameState.Playing &&
        Cursor.lockState == CursorLockMode.Locked;


    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        // Game belum dimulai ketika Level01 pertama kali dibuka
        missionStarted = false;

        currentState = GameState.Playing;

        // Reset statistik
        sortedTrashCount = 0;
        correctCount = 0;
        wrongCount = 0;

        // Target sampah mengikuti jumlah sampah yang benar-benar ada di scene.
        if (autoCountTrashInScene)
        {
            int count = FindObjectsByType<TrashItem>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None).Length;

            if (count > 0)
                totalTrashInScene = count;
        }

        // Sembunyikan panel hasil
        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        // Saat tutorial / awal level,
        // cursor harus bebas
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    // =========================================================
    // MULAI MISI
    // =========================================================

    public void StartMission()
    {
        // Jangan mulai ulang jika misi sudah aktif
        if (missionStarted)
            return;

        // Pastikan state kembali Playing
        currentState = GameState.Playing;

        // Tandai misi sudah dimulai
        missionStarted = true;

        // Sembunyikan panel hasil jika masih aktif
        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        // Mulai timer
        if (TimerManager.Instance != null)
        {
            TimerManager.Instance.StartTimer();
        }

        // Mulai pelacakan misi pengumpulan sampah
        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.StartMission();
        }

        // Kunci cursor agar gameplay aktif
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    // =========================================================
    // CEK PROGRES SAMPAH
    // =========================================================

    public void RegisterSortedTrash(bool isCorrect)
    {
        // Jangan menerima input setelah game selesai
        if (currentState != GameState.Playing)
            return;

        // Jangan menghitung jika misi belum dimulai
        if (!missionStarted)
            return;

        // Tambah jumlah sampah yang sudah dipilah
        sortedTrashCount++;

        // =====================================================
        // JAWABAN BENAR
        // =====================================================

        if (isCorrect)
        {
            correctCount++;

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(10);
            }
        }

        // =====================================================
        // JAWABAN SALAH
        // =====================================================

        else
        {
            wrongCount++;

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.SubtractScore(5);
            }
        }

        // =====================================================
        // CEK APAKAH SEMUA SAMPAH SUDAH SELESAI
        // =====================================================

        if (sortedTrashCount >= totalTrashInScene)
        {
            EndGame();
        }
    }


    // =========================================================
    // AKHIR GAME
    // =========================================================

    public void EndGame()
    {
        // Jangan menjalankan EndGame dua kali
        if (currentState != GameState.Playing)
            return;

        // Pastikan jumlah maksimal tidak melebihi target
        if (sortedTrashCount > totalTrashInScene)
        {
            sortedTrashCount = totalTrashInScene;
        }

        // =====================================================
        // COMPLETION BONUS
        // =====================================================

        if (sortedTrashCount >= totalTrashInScene &&
            completionBonus > 0 &&
            ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(completionBonus);
        }

        // =====================================================
        // AMBIL SKOR AKHIR
        // =====================================================

        int finalScore = 0;

        if (ScoreManager.Instance != null)
        {
            finalScore = ScoreManager.Instance.currentScore;
        }

        // =====================================================
        // HENTIKAN INPUT GAMEPLAY
        // =====================================================

        missionStarted = false;

        // Tutup panel pemilahan jika masih terbuka
        TrashBinInteractable.CloseOpenPanel();

        // Pelankan musik latar agar jingle menang/kalah terdengar jelas
        BgmPlayer.StopWithFade();

        // Bebaskan cursor untuk layar hasil
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // =====================================================
        // CEK MENANG / KALAH
        // =====================================================

        if (finalScore >= minScoreToWin)
        {
            currentState = GameState.Won;

            if (winPanel != null)
            {
                winPanel.SetActive(true);
            }

            GameSfx.PlayGameResult(true);

            if (winFinalScoreText != null)
            {
                winFinalScoreText.text =
                    $"MENANG! Benar: {correctCount}/{totalTrashInScene} " +
                    $"| Skor Akhir: {finalScore}";
            }

            if (winCoinScoreText != null)
            {
                winCoinScoreText.text = finalScore.ToString();
            }

            if (winRemainingTimeText != null)
            {
                float remaining = TimerManager.Instance != null
                    ? TimerManager.Instance.timeRemaining
                    : 0f;

                winRemainingTimeText.text = TimerManager.FormatTime(remaining);
            }
        }
        else
        {
            currentState = GameState.Lost;

            if (losePanel != null)
            {
                losePanel.SetActive(true);
            }

            GameSfx.PlayGameResult(false);

            if (loseFinalScoreText != null)
            {
                loseFinalScoreText.text =
                    $"KALAH! Benar: {correctCount}/{totalTrashInScene} " +
                    $"| Skor Akhir: {finalScore} " +
                    $"(Minimal {minScoreToWin})";
            }
        }

        // =====================================================
        // EDUCATION SUMMARY
        // =====================================================

        if (EducationManager.Instance != null)
        {
            EducationManager.Instance.ShowEducationSummary(
                currentState == GameState.Won,
                correctCount,
                totalTrashInScene
            );
        }
    }


    // =========================================================
    // RETRY / RESTART GAME
    // =========================================================

    public void RestartGame()
    {
        // Pastikan time scale kembali normal
        Time.timeScale = 1f;

        // Reset cursor sebelum scene dimuat ulang
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Load ulang scene aktif
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}