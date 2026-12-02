using UnityEngine;
using TMPro;

/// <summary>
/// Memperbarui angka progres 3 misi level di HUD:
///   1. Kumpulkan sampah  (MissionManager - sampah diambil)
///   2. Pilah sampah      (GameManager    - sampah dipilah)
///   3. Peroleh koin      (ScoreManager vs GameManager.minScoreToWin)
/// Hanya teks progres (contoh "3/15") yang diubah. Nama misi, teks tutorial,
/// dan gaya/warna teks dibiarkan sesuai yang diatur di scene.
/// </summary>
public class MissionTrackerUI : MonoBehaviour
{
    [Header("Teks Progres Misi")]
    public TMP_Text collectProgressText;
    public TMP_Text sortProgressText;
    public TMP_Text coinProgressText;

    // Cache agar teks hanya dibangun ulang ketika nilainya berubah.
    private int lastTotal = -1, lastCollected = -1, lastSorted = -1, lastScore = -1, lastTargetScore = -1;

    private void Update()
    {
        Refresh(false);
    }

    public void Refresh(bool force = true)
    {
        int totalTrash = GetTotalTrash();

        int collected = MissionManager.Instance != null ? MissionManager.Instance.TotalCollected : 0;
        int sorted = GameManager.Instance != null ? GameManager.Instance.sortedTrashCount : 0;
        int score = ScoreManager.Instance != null ? ScoreManager.Instance.currentScore : 0;
        int targetScore = GameManager.Instance != null ? GameManager.Instance.minScoreToWin : 100;

        if (!force &&
            totalTrash == lastTotal && collected == lastCollected &&
            sorted == lastSorted && score == lastScore && targetScore == lastTargetScore)
        {
            return;
        }

        lastTotal = totalTrash;
        lastCollected = collected;
        lastSorted = sorted;
        lastScore = score;
        lastTargetScore = targetScore;

        SetProgress(collectProgressText, collected, totalTrash);
        SetProgress(sortProgressText, sorted, totalTrash);
        SetProgress(coinProgressText, score, targetScore);
    }

    private int GetTotalTrash()
    {
        if (MissionManager.Instance != null && MissionManager.Instance.missionActive)
            return MissionManager.Instance.TotalTarget;

        if (GameManager.Instance != null)
            return GameManager.Instance.totalTrashInScene;

        return 0;
    }

    private static void SetProgress(TMP_Text text, int current, int target)
    {
        if (text == null)
            return;

        string value = $"{Mathf.Min(current, target)}/{target}";

        if (text.text != value)
            text.text = value;
    }
}
