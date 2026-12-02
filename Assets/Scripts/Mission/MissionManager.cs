using UnityEngine;

public enum TrashType
{
    Organik,
    Anorganik,
    B3
}

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance;

    [Header("Target Sampah")]
    public int targetOrganik = 5;
    public int targetAnorganik = 5;
    public int targetBerbahaya = 5;

    [Header("Progres Sampah")]
    public int collectedOrganik = 0;
    public int collectedAnorganik = 0;
    public int collectedBerbahaya = 0;

    [Header("Pengaturan Otomatis")]
    [Tooltip("Hitung target per kategori dari TrashItem yang ada di scene saat misi dimulai.")]
    public bool autoTargetsFromScene = true;

    [Header("Status Misi")]
    public bool missionActive = false;
    public bool missionCompleted = false;

    public int TotalTarget => targetOrganik + targetAnorganik + targetBerbahaya;
    public int TotalCollected => collectedOrganik + collectedAnorganik + collectedBerbahaya;

    private void Awake()
    {
        Instance = this;
    }

    public void StartMission()
    {
        if (missionActive || missionCompleted)
            return;

        if (autoTargetsFromScene)
            CountTargetsFromScene();

        missionActive = true;
        collectedOrganik = 0;
        collectedAnorganik = 0;
        collectedBerbahaya = 0;

        Debug.Log($"Misi dimulai! Kumpulkan {TotalTarget} sampah " +
                  $"(Organik: {targetOrganik}, Anorganik: {targetAnorganik}, Berbahaya: {targetBerbahaya}).");
    }

    public void CollectTrash(TrashType type)
    {
        if (!missionActive || missionCompleted)
            return;

        switch (type)
        {
            case TrashType.Organik:
                collectedOrganik++;
                break;
            case TrashType.Anorganik:
                collectedAnorganik++;
                break;
            case TrashType.B3:
                collectedBerbahaya++;
                break;
        }

        Debug.Log($"Sampah {type} diambil! Progres: {TotalCollected}/{TotalTarget} " +
                  $"[Organik: {collectedOrganik}/{targetOrganik}, " +
                  $"Anorganik: {collectedAnorganik}/{targetAnorganik}, " +
                  $"Berbahaya: {collectedBerbahaya}/{targetBerbahaya}]");

        if (collectedOrganik >= targetOrganik &&
            collectedAnorganik >= targetAnorganik &&
            collectedBerbahaya >= targetBerbahaya)
        {
            CompleteMission();
        }
    }

    private void CountTargetsFromScene()
    {
        TrashItem[] items = FindObjectsByType<TrashItem>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None);

        if (items.Length == 0)
            return;

        targetOrganik = 0;
        targetAnorganik = 0;
        targetBerbahaya = 0;

        foreach (TrashItem item in items)
        {
            switch (item.trashType)
            {
                case TrashType.Organik: targetOrganik++; break;
                case TrashType.Anorganik: targetAnorganik++; break;
                case TrashType.B3: targetBerbahaya++; break;
            }
        }
    }

    private void CompleteMission()
    {
        missionActive = false;
        missionCompleted = true;

        Debug.Log($"Misi berhasil diselesaikan! Semua {TotalTarget} sampah terkumpul.");
    }
}