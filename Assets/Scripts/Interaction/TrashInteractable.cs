using UnityEngine;

public enum TrashCategory
{
    Organik,
    Anorganik,
    BahanBerbahaya,
}

public class TrashInteractable : MonoBehaviour, IInteractable
{
    [Header("Pengaturan Sampah (Rahasia - Pemain Tebak Sendiri)")]
    public TrashCategory category;
    public string trashName = "Botol Plastik";
    public Sprite trashIcon;

    public string GetInteractionPrompt()
    {
        return $"Ambil {trashName}";
    }

    public void Interact()
    {
        if (InteractionController.Instance != null)
        {
            InteractionController.Instance.AddTrashToBag(this);
        }
    }
}