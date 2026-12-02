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

        MissionManager mission = MissionManager.Instance;
        if (mission == null || !mission.missionActive || mission.missionCompleted)
        {
            compassArrow.gameObject.SetActive(false);
            return;
        }

        TrashBagInteractable nearestTrash = FindNearestTrash();

        if (nearestTrash == null)
        {
            compassArrow.gameObject.SetActive(false);
            return;
        }

        compassArrow.gameObject.SetActive(true);
        PointArrowToTarget(nearestTrash.transform.position);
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