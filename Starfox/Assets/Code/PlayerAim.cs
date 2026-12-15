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
    public LayerMask aimMask;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Hide the cursor and lock it inside the game window
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    // Update is called once per frame
    void Update()
    {
        // Get the mouse position in screen space
        Vector2 mousePos = Mouse.current.position.ReadValue();
        // Create a ray from the camera to the mouse position
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        // Get the point on the ray at the specified distance
        Vector3 aimPoint = ray.GetPoint(aimDistance);
        // If the ray hits something far enough ahead, aim exactly at that point
        if(Physics.Raycast(ray, out RaycastHit hit, aimRange, aimMask, QueryTriggerInteraction.Ignore) && hit.distance > minAimDistance)
        {
            aimPoint = hit.point;
        }
        // Make the player look at the aim point
        transform.LookAt(aimPoint);

        // Move the crosshair to the mouse position
        crosshair.position = new Vector3(mousePos.x, mousePos.y, 0);
    }
}
