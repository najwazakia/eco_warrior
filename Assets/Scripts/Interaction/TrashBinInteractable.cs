using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TrashBinInteractable : MonoBehaviour, IInteractable
{
    [Header("UI Panel Pemilahan")]
    public GameObject sortingChoicePanel;
    public TMP_Text selectedTrashInfoText;
    public Button[] hotbarSlotButtons;

    private static int selectedSlotIndex = 0;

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

            SelectHotbarSlot(0);
        }
    }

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

    public void SelectCategoryByIndex(int categoryIndex)
    {
        if (InteractionController.Instance == null) return;

        var items = InteractionController.Instance.bagItems;
        if (items.Count == 0 || selectedSlotIndex >= items.Count) return;

        TrashCategory chosenCategory = (TrashCategory)categoryIndex;
        TrashItemData currentTrash = items[selectedSlotIndex];

        bool isCorrect = (currentTrash.category == chosenCategory);

        if (isCorrect && EducationManager.Instance != null)
        {
            EducationManager.Instance.ShowNextFactOnHud();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterSortedTrash(isCorrect);
        }

        InteractionController.Instance.RemoveTrashAt(selectedSlotIndex);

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

    if (GameManager.Instance == null ||
        GameManager.Instance.currentState ==
        GameManager.GameState.Playing)
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
}