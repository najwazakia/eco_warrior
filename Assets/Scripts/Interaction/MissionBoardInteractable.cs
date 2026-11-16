
using UnityEngine;

public class MissionBoardInteractable : MonoBehaviour, IInteractable
{
    public string GetInteractionPrompt()
    {
        return "Lihat misi";
    }

    public void Interact()
    {
        Debug.Log("Mission Board dibuka!");
    }
}