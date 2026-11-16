
using UnityEngine;

public class TrashInteractable : MonoBehaviour, IInteractable
{
    public string GetInteractionPrompt()
    {
        return "Ambil sampah";
    }

    public void Interact()
    {
        Debug.Log("Sampah berhasil diambil!");

        Destroy(gameObject);
    }
}
