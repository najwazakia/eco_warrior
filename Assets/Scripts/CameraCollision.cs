
using UnityEngine;

public class CameraCollision : MonoBehaviour
{
    [Header("Camera Collision Settings")]
    public Transform cameraPivot;
    public float cameraDistance = 4.5f;
    public float collisionRadius = 0.2f;
    public float collisionOffset = 0.1f;

    void LateUpdate()
    {
        if (cameraPivot == null)
            return;

        // Menentukan posisi kamera yang diinginkan
        Vector3 direction = -cameraPivot.forward;

        Vector3 desiredPosition =
            cameraPivot.position + direction * cameraDistance;

        // Memeriksa apakah ada objek di antara pivot dan kamera
        RaycastHit hit;

        if (Physics.SphereCast(
            cameraPivot.position,
            collisionRadius,
            direction,
            out hit,
            cameraDistance
        ))
        {
            // Kamera mendekat jika ada penghalang
            float distance = Mathf.Max(
                0.1f,
                hit.distance - collisionOffset
            );

            transform.position =
                cameraPivot.position + direction * distance;
        }
        else
        {
            // Kembali ke jarak normal
            transform.position = desiredPosition;
        }
    }
}
