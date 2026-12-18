using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 15.0f;
    public float left_range = -8.0f;
    public float right_range = 8.0f;
    public float up_range = 5.0f;
    public float down_range = -3.0f;
    public Transform model;
    public float maxRoll = 30.0f;
    public float maxPitch = 30.0f;
    public float tiltSpeed = 8.0f;

    Vector2 knockback;

    // set the push from a collision separately from keyboard input
    public void SetKnockback(Vector2 velocity)
    {
        knockback = velocity;
    }

    void Update()
    {
        int horizontal = 0;
        int vertical = 0;
        Keyboard keyboard = Keyboard.current;

        // Opposite keys cancel each other on the same axis.
        if (keyboard.aKey.isPressed) horizontal--;
        if (keyboard.dKey.isPressed) horizontal++;
        if (keyboard.wKey.isPressed) vertical++;
        if (keyboard.sKey.isPressed) vertical--;

        // Move in local X and Y. The rail handles forward movement.
        Vector3 pos = transform.localPosition;
        pos += new Vector3(horizontal, vertical, 0) * speed * Time.deltaTime;
        // Apply the impact velocity and gradually reduce it to zero.
        pos += (Vector3)knockback * Time.deltaTime;
        knockback = Vector2.MoveTowards(knockback, Vector2.zero, 80f * Time.deltaTime);
        // keep the ship inside the flight area even after a hit
        pos.x = Mathf.Clamp(pos.x, left_range, right_range);
        pos.y = Mathf.Clamp(pos.y, down_range, up_range);
        transform.localPosition = pos;

        // Tilt the player model based on horizontal and vertical input
        float roll = -horizontal * maxRoll;
        float pitch = -vertical * maxPitch;
        // Convert pitch around X and roll around Z into the target rotation.
        Quaternion target_Rotation = Quaternion.Euler(pitch, 0, roll);
        // Smoothly interpolate between the current rotation and the target rotation
        model.localRotation = Quaternion.Slerp(model.localRotation, target_Rotation, tiltSpeed * Time.deltaTime);
    }
}
