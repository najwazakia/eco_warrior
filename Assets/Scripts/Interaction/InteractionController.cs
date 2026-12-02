
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

[System.Serializable]
public class TrashItemData
{
    [Header("Data Sampah")]
    public string trashName;
    public TrashType category;
    public Sprite icon;

    public TrashItemData(
        string name,
        TrashType type,
        Sprite sprite)
    {
        trashName = name;
        category = type;
        icon = sprite;
    }
}

public class InteractionController : MonoBehaviour
{
    public static InteractionController Instance;

    // =========================================
    // INTERACTION SETTINGS
    // =========================================

    [Header("Interaction Settings")]
    public float interactionRange = 2.5f;

    public LayerMask interactableLayer = ~0;

    // =========================================
    // NEW INPUT SYSTEM
    // =========================================

    [Header("New Input System")]
    public Key interactionKey = Key.E;

    public float holdDuration = 0.8f;

    private float currentHoldTimer = 0f;

    // =========================================
    // INVENTORY / HOTBAR
    // =========================================

    [Header("Sistem Tas / Hotbar")]
    public int maxBagCapacity = 5;

    public List<TrashItemData> bagItems =
        new List<TrashItemData>();

    // =========================================
    // HOTBAR UI
    // =========================================

    [Header("UI Hotbar Bawah (5 Slot)")]
    public TMP_Text[] hotbarSlotTexts;

    public Image[] hotbarSlotIcons;

    // =========================================
    // INTERACTION PROMPT UI
    // =========================================

    [Header("UI Interaction Prompt")]
    public GameObject interactionPrompt;

    public TMP_Text interactionPromptText;

    [Tooltip("Ring progres saat menahan tombol interaksi (opsional).")]
    public CircularLoading holdProgress;

    // =========================================
    // BAG CAPACITY UI
    // =========================================

    [Header("UI Kapasitas Tas (contoh: 3/5)")]
    [Tooltip("Semua lapisan teks kapasitas (shadow, outline, utama).")]
    public TMP_Text[] bagCapacityTexts;

    // =========================================
    // PRIVATE VARIABLES
    // =========================================

    private IInteractable currentInteractable;

    // =========================================
    // AWAKE
    // =========================================

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // =========================================
    // START
    // =========================================

    private void Start()
    {
        HideInteractionPrompt();

        UpdateHotbarUI();
    }

    // =========================================
    // UPDATE
    // =========================================

    private void Update()
    {
        // Hentikan interaksi ketika gameplay tidak aktif.
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsGameplayActive)
        {
            ResetInteraction();
            return;
        }

        // Hentikan interaksi ketika game tidak dalam kondisi Playing.
        if (GameManager.Instance != null &&
            GameManager.Instance.currentState !=
            GameManager.GameState.Playing)
        {
            ResetInteraction();
            return;
        }

        // Jangan berinteraksi ketika cursor bebas.
        if (Cursor.visible &&
            Cursor.lockState == CursorLockMode.None)
        {
            ResetInteraction();
            return;
        }

        DetectNearbyInteractable();

        HandleInteraction();
    }

    // =========================================
    // DETECT NEARBY INTERACTABLE
    // =========================================

    private void DetectNearbyInteractable()
    {
        IInteractable previousInteractable =
            currentInteractable;

        currentInteractable = null;

        Collider[] nearbyObjects =
            Physics.OverlapSphere(
                transform.position,
                interactionRange,
                interactableLayer
            );

        float closestDistance = Mathf.Infinity;

        foreach (Collider col in nearbyObjects)
        {
            IInteractable interactable =
                col.GetComponentInParent<IInteractable>();

            if (interactable == null)
                continue;

            // Jangan ambil sampah jika tas penuh.
            if (interactable is TrashBagInteractable &&
                bagItems.Count >= maxBagCapacity)
            {
                continue;
            }

            // Jangan buka tempat sampah jika inventory kosong.
            if (interactable is TrashBinInteractable &&
                bagItems.Count == 0)
            {
                continue;
            }

            float distance =
                Vector3.Distance(
                    transform.position,
                    col.ClosestPoint(transform.position)
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;

                currentInteractable = interactable;
            }
        }

        // Reset progress jika target berubah.
        if (previousInteractable != currentInteractable)
        {
            currentHoldTimer = 0f;
        }

        UpdateInteractionPrompt();
    }

    // =========================================
    // HANDLE INTERACTION
    // =========================================

    private void HandleInteraction()
    {
        if (currentInteractable == null)
        {
            currentHoldTimer = 0f;

            HideInteractionPrompt();

            return;
        }

        if (Keyboard.current == null)
            return;

        var keyControl =
            Keyboard.current[interactionKey];

        if (keyControl == null)
            return;

        // =====================================
        // TRASH BAG - HOLD E
        // =====================================

        if (currentInteractable is TrashBagInteractable)
        {
            if (keyControl.isPressed)
            {
                currentHoldTimer += Time.deltaTime;

                UpdateInteractionPrompt();

                if (holdProgress != null)
                {
                    holdProgress.SetProgress(
                        currentHoldTimer / Mathf.Max(holdDuration, 0.01f));
                }

                if (currentHoldTimer >= holdDuration)
                {
                    IInteractable target =
                        currentInteractable;

                    currentHoldTimer = 0f;

                    currentInteractable = null;

                    HideInteractionPrompt();

                    target.Interact();
                }
            }
            else
            {
                currentHoldTimer = 0f;

                HideHoldProgress();

                UpdateInteractionPrompt();
            }
        }

        // =====================================
        // TRASH BIN - PRESS E
        // =====================================

        else if (currentInteractable is TrashBinInteractable)
        {
            currentHoldTimer = 0f;

            if (keyControl.wasPressedThisFrame)
            {
                IInteractable target =
                    currentInteractable;

                currentInteractable = null;

                HideInteractionPrompt();

                target.Interact();
            }
        }
    }

    // =========================================
    // UPDATE INTERACTION PROMPT
    // =========================================

    private void UpdateInteractionPrompt()
    {
        if (currentInteractable == null)
        {
            HideInteractionPrompt();

            return;
        }

        // Prompt untuk mengambil sampah.
        if (currentInteractable is TrashBagInteractable)
        {
            int percent = Mathf.Clamp(
                Mathf.RoundToInt(
                    (currentHoldTimer /
                    Mathf.Max(holdDuration, 0.01f)) * 100f
                ),
                0,
                100
            );

            if (holdProgress != null)
            {
                // Progres ditampilkan oleh ring, teks cukup singkat.
                ShowInteractionPrompt("Tahan [E]\nAmbil Sampah");
            }
            else if (currentHoldTimer > 0f)
            {
                ShowInteractionPrompt(
                    $"Tahan [E] untuk mengambil sampah... {percent}%"
                );
            }
            else
            {
                ShowInteractionPrompt(
                    "Tahan [E] untuk mengambil sampah"
                );
            }
        }

        // Prompt untuk membuka tempat sampah.
        else if (currentInteractable is TrashBinInteractable)
        {
            ShowInteractionPrompt("Tekan [E]\nPilah Sampah");
        }
    }

    // =========================================
    // SHOW INTERACTION PROMPT
    // =========================================

    private void ShowInteractionPrompt(string message)
    {
        if (interactionPrompt == null)
            return;

        interactionPrompt.SetActive(true);

        if (interactionPromptText != null)
        {
            interactionPromptText.text = message;
        }
    }

    // =========================================
    // HIDE INTERACTION PROMPT
    // =========================================

    private void HideInteractionPrompt()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        HideHoldProgress();
    }

    private void HideHoldProgress()
    {
        if (holdProgress != null)
        {
            holdProgress.Hide();
        }
    }

    // =========================================
    // RESET INTERACTION
    // =========================================

    private void ResetInteraction()
    {
        currentInteractable = null;

        currentHoldTimer = 0f;

        HideInteractionPrompt();
    }

    // =========================================
    // ADD TRASH TO BAG
    // =========================================

    public void AddTrashToBag(TrashItem trash)
    {
        if (trash == null)
            return;

        if (bagItems.Count >= maxBagCapacity)
        {
            Debug.Log("Tas sudah penuh!");

            return;
        }

        // Simpan data sampah secara mandiri.
        bagItems.Add(
            new TrashItemData(
                trash.trashName,
                trash.trashType,
                trash.trashSprite
            )
        );

        Debug.Log(
            "Berhasil mengambil: " +
            trash.trashName +
            " | Kategori: " +
            trash.trashType
        );

        GameSfx.PlayPickup();

        // Sinkronkan progres misi dan inventory.
        if (MissionManager.Instance != null)
        {
            MissionManager.Instance.CollectTrash(trash.trashType);
        }

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(trash);
        }

        // Hapus GameObject sampah dari Scene.
        Destroy(trash.gameObject);

        UpdateHotbarUI();
    }

    // =========================================
    // REMOVE TRASH FROM BAG
    // =========================================

    public void RemoveTrashAt(int index)
    {
        if (index < 0 || index >= bagItems.Count)
            return;

        bagItems.RemoveAt(index);

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.RemoveItem(index);
        }

        UpdateHotbarUI();
    }

    // =========================================
    // GET TRASH DATA
    // =========================================

    public TrashItemData GetTrashAt(int index)
    {
        if (index < 0 || index >= bagItems.Count)
            return null;

        return bagItems[index];
    }

    // =========================================
    // UPDATE HOTBAR UI
    // =========================================

    public void UpdateHotbarUI()
    {
        if (bagCapacityTexts != null)
        {
            string capacity = $"{bagItems.Count}/{maxBagCapacity}";

            foreach (TMP_Text text in bagCapacityTexts)
            {
                if (text != null)
                    text.text = capacity;
            }
        }

        for (int i = 0; i < maxBagCapacity; i++)
        {
            bool hasItem = i < bagItems.Count;

            // Update nama sampah.
            if (hotbarSlotTexts != null &&
                i < hotbarSlotTexts.Length &&
                hotbarSlotTexts[i] != null)
            {
                hotbarSlotTexts[i].text =
                    hasItem ? bagItems[i].trashName : "";
            }

            // Update icon sampah.
            if (hotbarSlotIcons != null &&
                i < hotbarSlotIcons.Length &&
                hotbarSlotIcons[i] != null)
            {
                if (hasItem && bagItems[i].icon != null)
                {
                    hotbarSlotIcons[i].sprite =
                        bagItems[i].icon;

                    hotbarSlotIcons[i].enabled = true;
                }
                else
                {
                    hotbarSlotIcons[i].sprite = null;

                    hotbarSlotIcons[i].enabled = false;
                }
            }
        }
    }

    // =========================================
    // GIZMOS
    // =========================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionRange
        );
    }
}
