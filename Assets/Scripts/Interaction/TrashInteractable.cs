using UnityEngine;

public class TrashInteractable : MonoBehaviour, IInteractable
{
    [Header("Pengaturan Sampah")]
    public TrashType trashType;

    private bool isCollected = false;

    public string GetInteractionPrompt()
    {
        MissionManager mission = MissionManager.Instance;

        if (mission == null)
            return "Misi tidak tersedia";

        if (mission.missionCompleted)
            return "Misi sudah selesai";

        if (!mission.missionActive)
            return "Mulai misi terlebih dahulu";

        return "Ambil sampah " + trashType.ToString();
    }

    public void Interact()
    {
        if (isCollected)
            return;

        MissionManager mission = MissionManager.Instance;

        if (mission == null)
        {
            Debug.LogError("MissionManager tidak ditemukan!");
            return;
        }

        if (mission.missionCompleted)
        {
            Debug.Log("Misi sudah selesai!");
            return;
        }

        if (!mission.missionActive)
        {
            Debug.Log("Mulai misi terlebih dahulu!");
            return;
        }

        isCollected = true;
        mission.CollectTrash(trashType);
        Destroy(gameObject);
    }
}