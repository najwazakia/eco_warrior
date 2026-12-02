using UnityEngine;

public class TrashCompass : MonoBehaviour
{
    [Header("Referensi")]
    public Transform playerTransform;      // Objek Player
    public Transform cameraTransform;      // Main Camera di dalam CameraPivot
    public RectTransform compassArrow;     // UI panah / placeholder kompas

    [Header("Pengaturan")]
    public float rotationSpeed = 10f;

    void Update()
    {
        if (compassArrow == null || playerTransform == null)
            return;

        if (!IsMissionRunning())
        {
            compassArrow.gameObject.SetActive(false);
            return;
        }

        Transform target = FindTarget();

        if (target == null)
        {
            compassArrow.gameObject.SetActive(false);
            return;
        }

        compassArrow.gameObject.SetActive(true);
        PointArrowToTarget(target.position);
    }

    bool IsMissionRunning()
    {
        if (GameManager.Instance != null)
        {
            return GameManager.Instance.missionStarted &&
                   GameManager.Instance.currentState == GameManager.GameState.Playing;
        }

        MissionManager mission = MissionManager.Instance;
        return mission != null && mission.missionActive && !mission.missionCompleted;
    }

    // Tas belum penuh & masih ada sampah -> sampah terdekat.
    // Tas penuh atau sampah habis (tapi tas berisi) -> tempat sampah terdekat.
    Transform FindTarget()
    {
        InteractionController bag = InteractionController.Instance;
        int bagCount = bag != null ? bag.bagItems.Count : 0;
        bool bagFull = bag != null && bagCount >= bag.maxBagCapacity;

        if (!bagFull)
        {
            TrashBagInteractable trash = FindNearestTrash();
            if (trash != null)
                return trash.transform;
        }

        if (bagCount > 0)
        {
            TrashBinInteractable bin = FindNearestBin();
            if (bin != null)
                return bin.transform;
        }

        return null;
    }

    TrashBinInteractable FindNearestBin()
    {
        TrashBinInteractable[] bins = FindObjectsByType<TrashBinInteractable>(FindObjectsSortMode.None);

        TrashBinInteractable nearest = null;
        float closestDistance = Mathf.Infinity;

        foreach (TrashBinInteractable bin in bins)
        {
            float distance = Vector3.Distance(playerTransform.position, bin.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearest = bin;
            }
        }

        return nearest;
    }

    TrashBagInteractable FindNearestTrash()
    {
        TrashBagInteractable[] allTrash = FindObjectsByType<TrashBagInteractable>(FindObjectsSortMode.None);

        TrashBagInteractable nearest = null;
        float closestDistance = Mathf.Infinity;

        foreach (TrashBagInteractable trash in allTrash)
        {
            float distance = Vector3.Distance(playerTransform.position, trash.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                nearest = trash;
            }
        }

        return nearest;
    }

    void PointArrowToTarget(Vector3 targetPosition)
    {
        Transform reference = cameraTransform != null ? cameraTransform : playerTransform;

        Vector3 directionToTarget = targetPosition - playerTransform.position;
        directionToTarget.y = 0f;

        Vector3 forward = reference.forward;
        forward.y = 0f;

        float angle = Vector3.SignedAngle(forward, directionToTarget, Vector3.up);
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, -angle);

        compassArrow.localRotation = Quaternion.Lerp(
            compassArrow.localRotation,
            targetRotation,
            Time.deltaTime * rotationSpeed
        );
    }
}