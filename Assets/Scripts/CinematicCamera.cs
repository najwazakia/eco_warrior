
using UnityEngine;

public class CinematicCamera : MonoBehaviour
{
    [Header("Camera Target")]
    public Transform target;

    [Header("Orbit Settings")]
    [Range(0.1f, 10f)]
    public float orbitSpeed = 2f;

    public float orbitRadius = 18f;
    public float cameraHeight = 7f;

    [Header("Look At Settings")]
    public Vector3 lookAtOffset = new Vector3(0f, 2f, 0f);

    private float currentAngle;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("Camera Target belum diatur!");
            enabled = false;
            return;
        }

        // Detect initial camera angle
        Vector3 direction = transform.position - target.position;

        currentAngle = Mathf.Atan2(
            direction.x,
            direction.z
        ) * Mathf.Rad2Deg;

        // Place camera at starting orbit position
        UpdateCameraPosition();
    }

    void LateUpdate()
    {
        // Rotate camera smoothly
        currentAngle += orbitSpeed * Time.deltaTime;

        // Keep angle within 0-360 degrees
        currentAngle %= 360f;

        UpdateCameraPosition();
    }

    void UpdateCameraPosition()
    {
        float angleRad = currentAngle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(
            Mathf.Sin(angleRad) * orbitRadius,
            cameraHeight,
            Mathf.Cos(angleRad) * orbitRadius
        );

        transform.position = target.position + offset;

        transform.LookAt(target.position + lookAtOffset);
    }
}
