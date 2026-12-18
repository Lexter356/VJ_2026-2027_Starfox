using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    // Where to aim when nothing is hit
    public float aimDistance = 120.0f;
    // Ignore things beside or behind the ship (the camera is behind it)
    public float minAimDistance = 20.0f;
    // How far the ray searches
    public float aimRange = 260.0f;
    public RectTransform crosshair;
    // choose which layers can stop the aiming ray
    public LayerMask aimMask;
    
    void Start()
    {
        // Hide the cursor and lock it inside the game window
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    // aim the weapon through the crosshair each frame
    void Update()
    {
        // Read the cursor in screen space and cast a ray through it into the scene.
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        // Use a fixed distance along the ray if there is no valid hit.
        Vector3 aimPoint = ray.GetPoint(aimDistance);
        // If the ray hits something far enough ahead, aim exactly at that point
        if(Physics.Raycast(ray, out RaycastHit hit, aimRange, aimMask, QueryTriggerInteraction.Ignore) && hit.distance > minAimDistance)
        {
            aimPoint = hit.point;
        }
        // Turn the weapon towards the chosen world-space point.
        transform.LookAt(aimPoint);

        // Keep the crosshair at the mouse position in screen space.
        crosshair.position = mousePos;
    }
}
