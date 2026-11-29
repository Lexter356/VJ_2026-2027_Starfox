using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    public float aimDistance = 50.0f;
    public RectTransform crosshair;
    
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
        // Make the player look at the aim point
        transform.LookAt(aimPoint);

        // Move the crosshair to the mouse position
        crosshair.position = new Vector3(mousePos.x, mousePos.y, 0);
    }
}
