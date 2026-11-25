using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
    public KeyCode interactionKey = KeyCode.E;
    public float holdDuration = 0.8f;

    [Header("Sistem Tas / Hotbar (Maksimal 5 Item)")]
    public int maxBagCapacity = 5;
    public List<TrashItemData> bagItems = new List<TrashItemData>();

    [Header("UI Hotbar Bawah (5 Kotak)")]
    public TMP_Text[] hotbarSlotTexts; // Isi dengan 5 teks di dalam kotak hotbar
    public Image[] hotbarSlotIcons;    // Opsional: isi dengan 5 Image ikon jika ada

    [Header("UI Reference")]
    public TMP_Text interactionPrompt;

    private IInteractable currentInteractable;
    private float currentHoldTimer = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (interactionPrompt != null)
            interactionPrompt.gameObject.SetActive(false);

        UpdateHotbarUI();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.currentState != GameManager.GameState.Playing)
            return;

        // Jika panel pemilahan sedang terbuka (kursor bebas), hentikan deteksi E sementara
        if (Cursor.visible && Cursor.lockState == CursorLockMode.None)
        {
            if (interactionPrompt != null) interactionPrompt.gameObject.SetActive(false);
            return;
        }

        DetectNearbyInteractable();
        HandleInteraction();
    }

    void DetectNearbyInteractable()
    {
        currentInteractable = null;

        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, interactionRange);
        float closestDistance = Mathf.Infinity;

        foreach (Collider col in nearbyObjects)
        {
            IInteractable interactable = col.GetComponentInParent<IInteractable>();
            if (interactable == null) continue;

            // Jika tas sudah penuh (5/5), abaikan sampah di tanah
            if (interactable is TrashInteractable && bagItems.Count >= maxBagCapacity)
                continue;

            // Jika tas masih kosong (0/5), tidak perlu interaksi dengan tempat sampah
            if (interactable is TrashBinInteractable && bagItems.Count == 0)
                continue;

            float distance = Vector3.Distance(transform.position, col.ClosestPoint(transform.position));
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

        if (Input.GetKey(interactionKey))
        {
            currentHoldTimer += Time.deltaTime;
            int percent = Mathf.Clamp(Mathf.RoundToInt((currentHoldTimer / holdDuration) * 100f), 0, 100);
            UpdatePrompt(percent);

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
            currentHoldTimer = 0f;
            UpdatePrompt(0);
        }
    }

    void UpdatePrompt(int holdPercent)
    {
        if (interactionPrompt == null) return;

        if (currentInteractable != null)
        {
            if (holdPercent > 0)
                interactionPrompt.text = $"Menahan [{interactionKey}] {currentInteractable.GetInteractionPrompt()}... {holdPercent}%";
            else
                interactionPrompt.text = $"Tahan [{interactionKey}] - {currentInteractable.GetInteractionPrompt()}";

            interactionPrompt.gameObject.SetActive(true);
        }
        else if (bagItems.Count >= maxBagCapacity)
        {
            interactionPrompt.text = $"Tas Penuh ({bagItems.Count}/{maxBagCapacity})! Segera buang ke Tempat Sampah";
            interactionPrompt.gameObject.SetActive(true);
        }
        else
        {
            interactionPrompt.gameObject.SetActive(false);
        }
    }

    public void AddTrashToBag(TrashInteractable trash)
    {
        if (bagItems.Count >= maxBagCapacity) return;

        // Simpan data sampah ke dalam tas & hilangkan objek 3D-nya (tidak terlihat di tangan)
        bagItems.Add(new TrashItemData(trash.trashName, trash.category, trash.trashIcon));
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

    public void UpdateHotbarUI()
    {
        for (int i = 0; i < maxBagCapacity; i++)
        {
            bool hasItem = i < bagItems.Count;

            if (hotbarSlotTexts != null && i < hotbarSlotTexts.Length && hotbarSlotTexts[i] != null)
            {
                hotbarSlotTexts[i].text = hasItem ? bagItems[i].trashName : "";
            }

            if (hotbarSlotIcons != null && i < hotbarSlotIcons.Length && hotbarSlotIcons[i] != null)
            {
                if (hasItem && bagItems[i].icon != null)
                {
                    hotbarSlotIcons[i].sprite = bagItems[i].icon;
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
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}