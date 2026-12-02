using UnityEngine;

public enum TrashType
{
    Organik,
    Anorganik,
    Berbahaya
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
            case TrashType.Berbahaya:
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

    private void CompleteMission()
    {
        missionActive = false;
        missionCompleted = true;

        Debug.Log("Misi berhasil diselesaikan! Semua 15 sampah terkumpul.");
    }
}