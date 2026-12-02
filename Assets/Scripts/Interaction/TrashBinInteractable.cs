using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TrashBinInteractable : MonoBehaviour, IInteractable
{
    [Header("UI Panel Pemilahan")]
    public GameObject sortingChoicePanel;
    public TMP_Text selectedTrashInfoText;
    public Button[] hotbarSlotButtons;

    [Header("Feedback Kartu Kategori (urutan: Organik, Anorganik, B3)")]
    public GameObject[] correctFeedback;
    public GameObject[] incorrectFeedback;
    public float feedbackDuration = 0.8f;

    [Header("Highlight Slot Terpilih")]
    public Color selectedSlotColor = new Color(1f, 0.92f, 0.5f, 1f);
    public Color normalSlotColor = Color.white;

    private static int selectedSlotIndex = 0;

    // Bin yang panelnya sedang terbuka (panel dipakai bersama oleh semua bin).
    private static TrashBinInteractable openBin;

    private Coroutine feedbackCoroutine;

    public static bool IsSortingOpen =>
        openBin != null &&
        openBin.sortingChoicePanel != null &&
        openBin.sortingChoicePanel.activeInHierarchy;

    private void Start()
    {
        if (sortingChoicePanel != null)
            sortingChoicePanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (openBin == this)
            openBin = null;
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
            openBin = this;
            HideAllFeedback();

            sortingChoicePanel.SetActive(true);
            GameSfx.PlayBinOpen();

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

        RefreshSlotButtons();
    }

    public void SelectCategoryByIndex(int categoryIndex)
    {
        if (InteractionController.Instance == null) return;

        var items = InteractionController.Instance.bagItems;
        if (items.Count == 0 || selectedSlotIndex >= items.Count) return;

        TrashType chosenCategory = (TrashType)categoryIndex;
        TrashItemData currentTrash = items[selectedSlotIndex];

        bool isCorrect = (currentTrash.category == chosenCategory);

        ShowFeedback(categoryIndex, isCorrect);
        GameSfx.PlaySortResult(isCorrect);

        if (isCorrect && EducationManager.Instance != null)
        {
            EducationManager.Instance.ShowNextFactOnHud();
        }

        // Hapus dari tas lebih dulu supaya kondisi tas sudah benar
        // ketika GameManager mengakhiri game pada sampah terakhir.
        InteractionController.Instance.RemoveTrashAt(selectedSlotIndex);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterSortedTrash(isCorrect);
        }

        if (InteractionController.Instance.bagItems.Count == 0)
        {
            CloseChoicePanel();
        }
        else
        {
            SelectHotbarSlot(Mathf.Min(selectedSlotIndex, InteractionController.Instance.bagItems.Count - 1));
        }
    }

    public void CloseChoicePanel()
    {
        if (feedbackCoroutine != null)
        {
            StopCoroutine(feedbackCoroutine);
            feedbackCoroutine = null;
        }

        HideAllFeedback();

        if (sortingChoicePanel != null)
            sortingChoicePanel.SetActive(false);

        if (openBin == this)
            openBin = null;

        // Kunci cursor hanya jika masih bermain dan tidak sedang pause.
        bool stillPlaying =
            GameManager.Instance == null ||
            GameManager.Instance.currentState == GameManager.GameState.Playing;

        bool paused = PauseManager.Instance != null && PauseManager.Instance.IsPaused();

        if (stillPlaying && !paused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    /// <summary>
    /// Menutup panel pemilahan yang sedang terbuka (dipakai saat pause / game selesai).
    /// </summary>
    public static void CloseOpenPanel()
    {
        if (openBin != null)
            openBin.CloseChoicePanel();
    }

    private void RefreshSlotButtons()
    {
        if (hotbarSlotButtons == null || InteractionController.Instance == null)
            return;

        int count = InteractionController.Instance.bagItems.Count;

        for (int i = 0; i < hotbarSlotButtons.Length; i++)
        {
            Button button = hotbarSlotButtons[i];
            if (button == null) continue;

            button.interactable = i < count;

            if (button.targetGraphic != null)
            {
                button.targetGraphic.color =
                    (i == selectedSlotIndex && i < count) ? selectedSlotColor : normalSlotColor;
            }
        }
    }

    private void ShowFeedback(int categoryIndex, bool isCorrect)
    {
        HideAllFeedback();

        GameObject[] group = isCorrect ? correctFeedback : incorrectFeedback;
        if (group == null || categoryIndex < 0 || categoryIndex >= group.Length || group[categoryIndex] == null)
            return;

        group[categoryIndex].SetActive(true);

        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        feedbackCoroutine = StartCoroutine(HideFeedbackAfterDelay());
    }

    private IEnumerator HideFeedbackAfterDelay()
    {
        yield return new WaitForSeconds(feedbackDuration);
        HideAllFeedback();
        feedbackCoroutine = null;
    }

    private void HideAllFeedback()
    {
        SetAllActive(correctFeedback, false);
        SetAllActive(incorrectFeedback, false);
    }

    private static void SetAllActive(GameObject[] objects, bool active)
    {
        if (objects == null) return;

        foreach (GameObject obj in objects)
        {
            if (obj != null)
                obj.SetActive(active);
        }
    }
}
