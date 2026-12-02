
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Distance")]
    [SerializeField] private float distance = 6f;
    [SerializeField] private float height = 1.5f;

    [Header("Mouse Settings")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float minVerticalAngle = -30f;
    [SerializeField] private float maxVerticalAngle = 70f;

    private float horizontalRotation;
    private float verticalRotation = 15f;

    private void Start()
    {
        if (target != null)
            horizontalRotation = target.eulerAngles.y;
    }

    private void LateUpdate()
    {
        if (GameManager.Instance != null &&
         !GameManager.Instance.IsGameplayActive)
    {
        return;
    }
        if (target == null || Mouse.current == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        horizontalRotation += mouseDelta.x * mouseSensitivity;
        verticalRotation -= mouseDelta.y * mouseSensitivity;

        verticalRotation = Mathf.Clamp(
            verticalRotation,
            minVerticalAngle,
            maxVerticalAngle
        );

        Quaternion rotation = Quaternion.Euler(
            verticalRotation,
            horizontalRotation,
            0f
        );

        Vector3 targetPosition =
            target.position + Vector3.up * height;

        Vector3 cameraPosition =
            targetPosition - rotation * Vector3.forward * distance;

        transform.position = cameraPosition;
        transform.rotation = rotation;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
