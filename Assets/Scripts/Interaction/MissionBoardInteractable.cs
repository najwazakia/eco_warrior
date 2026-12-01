using UnityEngine;

public class MissionBoardInteractable : MonoBehaviour, IInteractable
{
    public string GetInteractionPrompt()
    {
        MissionManager mission = MissionManager.Instance;

        if (mission == null)
            return "Lihat misi";

        if (mission.missionCompleted)
            return "Misi selesai";

        if (mission.missionActive)
            return "Lihat progres misi";

        return "Mulai misi";
    }

    public void Interact()
    {
        MissionManager mission = MissionManager.Instance;

        if (mission == null)
        {
            Debug.LogError("MissionManager tidak ditemukan!");
            return;
        }

        if (mission.missionCompleted)
        {
            Debug.Log("Misi sudah diselesaikan!");
        }
        else if (mission.missionActive)
        {
            Debug.Log($"Progres misi: {mission.TotalCollected}/{mission.TotalTarget} " +
                      $"(Organik: {mission.collectedOrganik}/{mission.targetOrganik}, " +
                      $"Anorganik: {mission.collectedAnorganik}/{mission.targetAnorganik}, " +
                      $"Berbahaya: {mission.collectedBerbahaya}/{mission.targetBerbahaya})");
        }
        else
        {
            mission.StartMission();
        }
    }
}