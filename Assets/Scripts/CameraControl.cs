using UnityEngine;
using UnityEngine.EventSystems; // Needed to detect UI interaction

public class CameraControl : MonoBehaviour
{
    public Transform target;    // Center of the room
    public float distance = 6f; // Camera distance from target
    public float rotationSpeed = 3f; // Sensitivity

    private float x = 0f;

    void Start()
    {
        if (target == null)
        {
            Debug.LogError("CameraControl: Please assign a target (room center).");
            return;
        }

        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        UpdateCameraPosition();
    }

    void LateUpdate()
    {
        HandleRotation();
        UpdateCameraPosition();
    }

    private void HandleRotation()
    {
        // Ignore input over UI
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        float dx = 0f;

        // Desktop: Left mouse drag
        if (Input.GetMouseButton(0))
        {
            dx = Input.GetAxis("Mouse X");
        }

        // Mobile: One-finger drag
        if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved)
        {
            dx = Input.GetTouch(0).deltaPosition.x * 0.1f;
        }

        // Apply rotation
        if (dx != 0f)
        {
            x += dx * rotationSpeed;
        }
    }

    private void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(0, x, 0);
        Vector3 position = rotation * new Vector3(0, 0, -distance) + target.position;

        transform.rotation = rotation;
        transform.position = position;
    }
}
