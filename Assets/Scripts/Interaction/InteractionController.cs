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

    // New Input System
    public Key interactionKey = Key.E;

    public float holdDuration = 0.8f;

    [Header("Sistem Tas / Hotbar (Maksimal 5 Item)")]
    public int maxBagCapacity = 5;
    public List<TrashItemData> bagItems = new List<TrashItemData>();

    [Header("UI Hotbar Bawah (5 Kotak)")]
    public TMP_Text[] hotbarSlotTexts;
    public Image[] hotbarSlotIcons;

    [Header("UI Reference")]
    public TMP_Text interactionPrompt;

    private IInteractable currentInteractable;
    private float currentHoldTimer = 0f;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);

        UpdateHotbarUI();
    }

    void Update()
    {
        if (GameManager.Instance != null &&
    !GameManager.Instance.IsGameplayActive)
        {
            return;
        }
        // Gameplay hanya berjalan ketika state Playing
        if (GameManager.Instance != null &&
            GameManager.Instance.currentState != GameManager.GameState.Playing)
        {
            currentHoldTimer = 0f;

            if (interactionPrompt != null)
                interactionPrompt.gameObject.SetActive(false);

            return;
        }

        // Jangan melakukan interaksi ketika cursor sedang bebas
        if (Cursor.visible &&
            Cursor.lockState == CursorLockMode.None)
        {
            currentHoldTimer = 0f;

            if (interactionPrompt != null)
                interactionPrompt.gameObject.SetActive(false);

            return;
        }

        DetectNearbyInteractable();
        HandleInteraction();
    }

    void DetectNearbyInteractable()
    {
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

            // Jangan ambil sampah jika tas sudah penuh
            if (interactable is TrashInteractable &&
                bagItems.Count >= maxBagCapacity)
            {
                continue;
            }

            // Jangan pilih tempat sampah jika tas kosong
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
    }

    void HandleInteraction()
    {
        if (currentInteractable == null)
        {
            currentHoldTimer = 0f;
            UpdatePrompt(0);
            return;
        }

        // =====================================================
        // NEW INPUT SYSTEM
        // Tombol E
        // =====================================================

        bool isInteractionKeyPressed =
            Keyboard.current != null &&
            Keyboard.current.eKey.isPressed;

        if (isInteractionKeyPressed)
        {
            currentHoldTimer += Time.deltaTime;

            int percent = Mathf.Clamp(
                Mathf.RoundToInt(
                    (currentHoldTimer / holdDuration) * 100f
                ),
                0,
                100
            );

            UpdatePrompt(percent);

            // Interaksi setelah menahan E selama 0.8 detik
            if (currentHoldTimer >= holdDuration)
            {
                currentInteractable.Interact();

                currentInteractable = null;
                currentHoldTimer = 0f;

                UpdatePrompt(0);
            }
        }
        else
        {
            // E dilepas sebelum 0.8 detik
            currentHoldTimer = 0f;
            UpdatePrompt(0);
        }
    }

    void UpdatePrompt(int holdPercent)
    {
        if (interactionPrompt == null)
            return;

        if (currentInteractable != null)
        {
            if (holdPercent > 0)
            {
                interactionPrompt.text =
                    $"Menahan [E] " +
                    $"{currentInteractable.GetInteractionPrompt()}... " +
                    $"{holdPercent}%";
            }
            else
            {
                interactionPrompt.text =
                    $"Tahan [E] - " +
                    $"{currentInteractable.GetInteractionPrompt()}";
            }

            interactionPrompt.gameObject.SetActive(true);
        }
        else if (bagItems.Count >= maxBagCapacity)
        {
            interactionPrompt.text =
                $"Tas Penuh ({bagItems.Count}/{maxBagCapacity})! " +
                $"Segera buang ke Tempat Sampah";

            interactionPrompt.gameObject.SetActive(true);
        }
        else
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    public void AddTrashToBag(TrashInteractable trash)
    {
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
        if (index >= 0 &&
            index < bagItems.Count)
        {
            bagItems.RemoveAt(index);
            UpdateHotbarUI();
        }
    }

    public void UpdateHotbarUI()
    {
        for (int i = 0; i < maxBagCapacity; i++)
        {
            bool hasItem = i < bagItems.Count;

            // Update nama item
            if (hotbarSlotTexts != null &&
                i < hotbarSlotTexts.Length &&
                hotbarSlotTexts[i] != null)
            {
                hotbarSlotTexts[i].text =
                    hasItem ? bagItems[i].trashName : "";
            }

            // Update icon
            if (hotbarSlotIcons != null &&
                i < hotbarSlotIcons.Length &&
                hotbarSlotIcons[i] != null)
            {
                if (hasItem &&
                    bagItems[i].icon != null)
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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            interactionRange
        );
    }
}