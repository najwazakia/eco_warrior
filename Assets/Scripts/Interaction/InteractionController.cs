using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

[System.Serializable]
public class TrashItemData
{
    public string trashName;
    public TrashCategory category;
    public Sprite icon;

    public TrashItemData(string name, TrashCategory cat, Sprite spr)
    {
        trashName = name;
        category = cat;
        icon = spr;
    }
}

public class InteractionController : MonoBehaviour
{
    public static InteractionController Instance;

    [Header("Interaction Settings")]
    public float interactionRange = 2.5f;
    public LayerMask interactableLayer = ~0;

    [Header("New Input System")]
    public Key interactionKey = Key.E;
    public float holdDuration = 0.8f;

    [Header("Sistem Tas / Hotbar (Maksimal 5 Item)")]
    public int maxBagCapacity = 5;
    public List<TrashItemData> bagItems = new List<TrashItemData>();

    [Header("UI Hotbar Bawah (5 Kotak)")]
    public TMP_Text[] hotbarSlotTexts;
    public Image[] hotbarSlotIcons;

    [Header("UI Prompt - Tahan untuk Mengambil Sampah")]
    public GameObject holdTrashPrompt;
    public TMP_Text holdTrashPromptText;

    [Header("UI Prompt - Instant untuk Membuka Tempat Sampah")]
    public GameObject instantBinPrompt;
    public TMP_Text instantBinPromptText;

    private IInteractable currentInteractable;
    private float currentHoldTimer = 0f;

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

    private void Start()
    {
        HideAllPrompts();
        UpdateHotbarUI();
    }

    private void Update()
    {
        // Gameplay tidak aktif.
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsGameplayActive)
        {
            ResetInteraction();
            return;
        }

        // Pastikan state permainan Playing.
        if (GameManager.Instance != null &&
            GameManager.Instance.currentState != GameManager.GameState.Playing)
        {
            ResetInteraction();
            return;
        }

        // Jangan interaksi ketika cursor bebas.
        if (Cursor.visible &&
            Cursor.lockState == CursorLockMode.None)
        {
            ResetInteraction();
            return;
        }

        DetectNearbyInteractable();
        HandleInteraction();
    }

    // =====================================================
    // DETEKSI OBJEK TERDEKAT
    // =====================================================

    private void DetectNearbyInteractable()
    {
        IInteractable previousInteractable = currentInteractable;

        currentInteractable = null;

        Collider[] nearbyObjects = Physics.OverlapSphere(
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

            // Jangan mengambil sampah jika tas penuh.
            if (interactable is TrashInteractable &&
                bagItems.Count >= maxBagCapacity)
            {
                continue;
            }

            // Jangan membuka tempat sampah jika tas kosong.
            if (interactable is TrashBinInteractable &&
                bagItems.Count == 0)
            {
                continue;
            }

            float distance = Vector3.Distance(
                transform.position,
                col.ClosestPoint(transform.position)
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentInteractable = interactable;
            }
        }

        // Reset hold timer jika target berubah.
        if (previousInteractable != currentInteractable)
        {
            currentHoldTimer = 0f;
        }

        UpdateInteractionPrompt();
    }

    // =====================================================
    // INPUT INTERACTION
    // =====================================================

    private void HandleInteraction()
    {
        if (currentInteractable == null)
        {
            currentHoldTimer = 0f;
            HideAllPrompts();
            return;
        }

        if (Keyboard.current == null)
            return;

        // Ambil kontrol tombol berdasarkan pengaturan Inspector.
        var keyControl = Keyboard.current[interactionKey];

        if (keyControl == null)
            return;

        // -------------------------------------------------
        // INTERAKSI SAMPAH: HOLD 0.8 DETIK
        // -------------------------------------------------

        if (currentInteractable is TrashInteractable)
        {
            if (keyControl.isPressed)
            {
                currentHoldTimer += Time.deltaTime;

                UpdateInteractionPrompt();

                if (currentHoldTimer >= holdDuration)
                {
                    currentInteractable.Interact();

                    currentInteractable = null;
                    currentHoldTimer = 0f;

                    HideAllPrompts();
                }
            }
            else
            {
                // Timer kembali nol ketika E dilepas.
                currentHoldTimer = 0f;
                UpdateInteractionPrompt();
            }
        }

        // -------------------------------------------------
        // INTERAKSI TEMPAT SAMPAH: INSTANT
        // -------------------------------------------------

        else if (currentInteractable is TrashBinInteractable)
        {
            currentHoldTimer = 0f;

            // Cukup tekan E sekali.
            if (keyControl.wasPressedThisFrame)
            {
                currentInteractable.Interact();

                currentInteractable = null;
                currentHoldTimer = 0f;

                HideAllPrompts();
            }
        }
    }

    // =====================================================
    // UPDATE PROMPT
    // =====================================================

    private void UpdateInteractionPrompt()
    {
        HideAllPrompts();

        if (currentInteractable == null)
            return;

        // Prompt mengambil sampah.
        if (currentInteractable is TrashInteractable)
        {
            if (holdTrashPrompt == null)
                return;

            holdTrashPrompt.SetActive(true);

            if (holdTrashPromptText != null)
            {
                if (currentHoldTimer > 0f)
                {
                    int percent = Mathf.Clamp(
                        Mathf.RoundToInt(
                            (currentHoldTimer /
                            Mathf.Max(holdDuration, 0.01f)) * 100f
                        ),
                        0,
                        100
                    );

                    holdTrashPromptText.text =
                        $"Tahan [E] untuk mengambil sampah... {percent}%";
                }
                else
                {
                    holdTrashPromptText.text =
                        "Tahan [E] untuk mengambil sampah";
                }
            }
        }

        // Prompt membuka tempat sampah.
        else if (currentInteractable is TrashBinInteractable)
        {
            if (instantBinPrompt == null)
                return;

            instantBinPrompt.SetActive(true);

            if (instantBinPromptText != null)
            {
                instantBinPromptText.text =
                    "Tekan [E] untuk membuka tempat sampah";
            }
        }
    }

    // =====================================================
    // HIDE DAN RESET PROMPT
    // =====================================================

    private void HideAllPrompts()
    {
        if (holdTrashPrompt != null)
            holdTrashPrompt.SetActive(false);

        if (instantBinPrompt != null)
            instantBinPrompt.SetActive(false);
    }

    private void ResetInteraction()
    {
        currentInteractable = null;
        currentHoldTimer = 0f;

        HideAllPrompts();
    }

    // =====================================================
    // SISTEM TAS
    // =====================================================

    public void AddTrashToBag(TrashInteractable trash)
    {
        if (trash == null)
            return;

        if (bagItems.Count >= maxBagCapacity)
            return;

        bagItems.Add(
            new TrashItemData(
                trash.trashName,
                trash.category,
                trash.trashIcon
            )
        );

        Destroy(trash.gameObject);

        UpdateHotbarUI();
    }

    public void RemoveTrashAt(int index)
    {
        if (index >= 0 && index < bagItems.Count)
        {
            bagItems.RemoveAt(index);
            UpdateHotbarUI();
        }
    }

    // =====================================================
    // UPDATE HOTBAR UI
    // =====================================================

    public void UpdateHotbarUI()
    {
        for (int i = 0; i < maxBagCapacity; i++)
        {
            bool hasItem = i < bagItems.Count;

            // Update nama item.
            if (hotbarSlotTexts != null &&
                i < hotbarSlotTexts.Length &&
                hotbarSlotTexts[i] != null)
            {
                hotbarSlotTexts[i].text =
                    hasItem ? bagItems[i].trashName : "";
            }

            // Update icon.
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
                    hotbarSlotIcons[i].enabled = false;
                }
            }
        }
    }

    // =====================================================
    // GIZMOS
    // =====================================================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionRange
        );
    }
}