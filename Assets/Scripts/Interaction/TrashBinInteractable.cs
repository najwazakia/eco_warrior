using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TrashBinInteractable : MonoBehaviour, IInteractable
{
    [Header("UI Panel Pemilahan")]
    public GameObject sortingChoicePanel;
    public TMP_Text selectedTrashInfoText; // Teks penunjuk sampah mana yang sedang dipilih
    public Button[] hotbarSlotButtons;     // 5 tombol slot hotbar di bawah layar

    private int selectedSlotIndex = 0;

    private void Start()
    {
        if (sortingChoicePanel != null)
            sortingChoicePanel.SetActive(false);
    }

    public string GetInteractionPrompt()
    {
        int count = InteractionController.Instance != null ? InteractionController.Instance.bagItems.Count : 0;
        return $"Pilah Sampah ({count} item di tas)";
    }

    public void Interact()
    {
        if (InteractionController.Instance == null || InteractionController.Instance.bagItems.Count == 0)
            return;

        if (sortingChoicePanel != null)
        {
            sortingChoicePanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            // Otomatis pilih slot pertama (index 0)
            SelectHotbarSlot(0);
        }
    }

    // Dipanggil saat pemain mengklik salah satu dari 5 kotak hotbar (0 sampai 4)
    public void SelectHotbarSlot(int slotIndex)
    {
        if (InteractionController.Instance == null) return;

        var items = InteractionController.Instance.bagItems;
        if (slotIndex < 0 || slotIndex >= items.Count) return;

        selectedSlotIndex = slotIndex;

        if (selectedTrashInfoText != null)
        {
            selectedTrashInfoText.text = $"Memilah: {items[selectedSlotIndex].trashName} (Slot {selectedSlotIndex + 1})";
        }
    }

    // Dipanggil oleh 3 Tombol Tempat Sampah (0 = Organik, 1 = BahanBerbahaya, 2 = Anorganik)
    public void SelectCategoryByIndex(int categoryIndex)
    {
        if (InteractionController.Instance == null) return;

        var items = InteractionController.Instance.bagItems;
        if (items.Count == 0 || selectedSlotIndex >= items.Count) return;

        TrashCategory chosenCategory = (TrashCategory)categoryIndex;
        TrashItemData currentTrash = items[selectedSlotIndex];

        bool isCorrect = (currentTrash.category == chosenCategory);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterSortedTrash(isCorrect);
        }

        // Hapus sampah yang barusan dipilah dari tas
        InteractionController.Instance.RemoveTrashAt(selectedSlotIndex);

        // Jika tas sudah kosong semua, otomatis tutup panel; jika masih ada sisa, pilih slot pertama berikutnya
        if (InteractionController.Instance.bagItems.Count == 0)
        {
            CloseChoicePanel();
        }
        else
        {
            SelectHotbarSlot(0);
        }
    }

    public void CloseChoicePanel()
    {
        if (sortingChoicePanel != null)
            sortingChoicePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}