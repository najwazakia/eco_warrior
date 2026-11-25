
using UnityEngine;
using TMPro;

public class InteractionController : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactionRange = 2.5f;
    public KeyCode interactionKey = KeyCode.E;
    public LayerMask interactableLayer;

    [Header("UI Reference")]
    public TMP_Text interactionPrompt;

    private IInteractable currentInteractable;

    void Start()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("Interaction Prompt belum di-assign!");
        }
    }

    void Update()
    {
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

        UpdatePrompt();
    }

    void HandleInteraction()
    {
        if (currentInteractable == null)
            return;

        if (Input.GetKeyDown(interactionKey))
        {
            currentInteractable.Interact();
            currentInteractable = null;
            UpdatePrompt();
        }
    }

    void UpdatePrompt()
    {
        if (interactionPrompt == null)
            return;

        if (currentInteractable != null)
        {
            interactionPrompt.text =
                interactionKey + " - " +
                currentInteractable.GetInteractionPrompt();

            interactionPrompt.gameObject.SetActive(true);
        }
        else
        {
            interactionPrompt.gameObject.SetActive(false);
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
