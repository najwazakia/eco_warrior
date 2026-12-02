using UnityEngine;
using TMPro;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance;

    [Header("Timer Settings")]
    [Tooltip("Durasi awal misi dalam detik. 300 = 05:00.")]
    public float timeRemaining = 300f;

    [Tooltip("Timer hanya berjalan setelah GameManager.StartMission().")]
    public bool isTimerRunning = false;

    [Header("UI Reference")]
    public TMP_Text timerText;

    private const float DefaultMissionTime = 300f;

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
        // Pastikan timer selalu mulai dari 05:00
        // dan BELUM berjalan saat tutorial.
        timeRemaining = DefaultMissionTime;
        isTimerRunning = false;

        UpdateTimerUI();
    }

    private void Update()
    {
        // Jangan jalankan timer sebelum misi dimulai.
        if (!isTimerRunning)
            return;

        // Pastikan GameManager masih dalam kondisi Playing.
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.currentState != GameManager.GameState.Playing)
                return;

            if (!GameManager.Instance.missionStarted)
                return;
        }

        // Kurangi waktu berdasarkan waktu nyata.
        timeRemaining -= Time.deltaTime;

        // Cegah nilai negatif.
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            isTimerRunning = false;

            UpdateTimerUI();

            // Waktu habis -> game selesai.
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndGame();
            }

            return;
        }

        UpdateTimerUI();
    }

    /// <summary>
    /// Memulai timer ketika misi benar-benar dimulai.
    /// Dipanggil oleh GameManager.StartMission().
    /// </summary>
    public void StartTimer()
    {
        // Jika waktu sudah habis, jangan mulai lagi.
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            isTimerRunning = false;
            UpdateTimerUI();
            return;
        }

        isTimerRunning = true;

        UpdateTimerUI();
    }

    /// <summary>
    /// Menghentikan timer sementara.
    /// Digunakan oleh sistem Pause.
    /// </summary>
    public void StopTimer()
    {
        isTimerRunning = false;

        UpdateTimerUI();
    }

    /// <summary>
    /// Reset timer kembali ke 05:00.
    /// </summary>
    public void ResetTimer()
    {
        timeRemaining = DefaultMissionTime;
        isTimerRunning = false;

        UpdateTimerUI();
    }

    /// <summary>
    /// Memperbarui tampilan timer menjadi MM:SS.
    /// Contoh: 300 detik -> 05:00
    /// </summary>
    private void UpdateTimerUI()
    {
        if (timerText == null)
            return;

        // Sesuai manual:
        // "05:00"
        // bukan "Waktu: 05:00"
        timerText.text = FormatTime(timeRemaining);
    }

    /// <summary>
    /// Format detik menjadi MM:SS. Contoh: 300 -> "05:00".
    /// </summary>
    public static string FormatTime(float totalSeconds)
    {
        totalSeconds = Mathf.Max(0f, totalSeconds);

        int minutes = Mathf.FloorToInt(totalSeconds / 60f);
        int seconds = Mathf.FloorToInt(totalSeconds % 60f);

        return $"{minutes:00}:{seconds:00}";
    }
}