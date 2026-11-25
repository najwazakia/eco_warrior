
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public static MissionManager Instance;

    public int targetTrash = 3;
    public int collectedTrash = 0;

    public bool missionActive = false;
    public bool missionCompleted = false;

    private void Awake()
    {
        Instance = this;
    }

    public void StartMission()
    {
        if (missionActive || missionCompleted)
            return;

        missionActive = true;
        collectedTrash = 0;

        Debug.Log("Misi dimulai! Kumpulkan "
            + targetTrash + " sampah.");
    }

    public void CollectTrash()
    {
        if (!missionActive || missionCompleted)
            return;

        collectedTrash++;

        Debug.Log("Progres misi: "
            + collectedTrash + "/" + targetTrash);

        if (collectedTrash >= targetTrash)
        {
            CompleteMission();
        }
    }

    private void CompleteMission()
    {
        missionActive = false;
        missionCompleted = true;

        Debug.Log("Misi berhasil diselesaikan!");
    }
}
