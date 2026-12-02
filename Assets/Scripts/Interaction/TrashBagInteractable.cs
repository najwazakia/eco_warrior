
using UnityEngine;

[RequireComponent(typeof(TrashItem))]
public class TrashBagInteractable : MonoBehaviour, IInteractable
{
    private TrashItem trashItem;

    private void Awake()
    {
        // Mengambil komponen TrashItem pada GameObject yang sama.
        trashItem = GetComponent<TrashItem>();

        if (trashItem == null)
        {
            Debug.LogError(
                "Komponen TrashItem tidak ditemukan pada " + gameObject.name
            );
        }
    }

    public string GetInteractionPrompt()
    {
        return "Tahan [E] untuk mengambil sampah";
    }

    public void Interact()
    {
        if (trashItem == null)
        {
            Debug.LogError("Data TrashItem tidak ditemukan!");
            return;
        }

        if (InteractionController.Instance == null)
        {
            Debug.LogError("InteractionController tidak ditemukan!");
            return;
        }

        if (InteractionController.Instance.bagItems.Count >=
            InteractionController.Instance.maxBagCapacity)
        {
            Debug.Log("Tas sudah penuh!");
            return;
        }

        // Kirim data TrashItem ke InteractionController.
        InteractionController.Instance.AddTrashToBag(trashItem);

        Debug.Log(
            "Berhasil mengambil sampah: " +
            trashItem.trashName +
            " | Kategori: " +
            trashItem.trashType
        );
    }
}