using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingHazard : MonoBehaviour
{
    public enum Motion { Vertical, Rotate, Horizontal }

    public Motion motion = Motion.Vertical;
    [Min(0f)] public float amplitude = 5f;
    [Min(0.1f)] public float period = 2f;
    public float rotationSpeed = 90f;
    [Range(0f, 1f)] public float phaseOffset = 0f;

    Rigidbody body;
    Vector3 origin;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        // use the starting position as the centre of the movement
        origin = body.position;
    }

    // move the rigidbody at each physics step
    void FixedUpdate()
    {
        if (motion != Motion.Rotate)
        {
            // use sine to move back and forth
            // phaseOffset lets obstacles start at different points in the cycle
            float movement = amplitude * Mathf.Sin(2f * Mathf.PI * (Time.fixedTime / period + phaseOffset));
            // choose horizontal or vertical movement
            Vector3 axis = motion == Motion.Horizontal ? Vector3.right : Vector3.up;
            body.MovePosition(origin + axis * movement);
        }
        else
        {
            // in rotation mode the offset adds extra degrees each step
            float rotation = rotationSpeed * Time.fixedDeltaTime + phaseOffset;
            // rotate around the local Z axis
            body.MoveRotation(body.rotation * Quaternion.AngleAxis(rotation, Vector3.forward));
        }
    }
}
