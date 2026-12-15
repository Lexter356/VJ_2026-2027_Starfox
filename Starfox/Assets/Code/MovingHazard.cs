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
        origin = body.position;
    }

    void FixedUpdate()
    {
        if (motion != Motion.Rotate)
        {
            float movement = amplitude * Mathf.Sin(2f * Mathf.PI * (Time.fixedTime / period + phaseOffset));
            Vector3 axis = motion == Motion.Horizontal ? Vector3.right : Vector3.up;
            body.MovePosition(origin + axis * movement);
        }
        else
        {
            float rotation = rotationSpeed * Time.fixedDeltaTime + phaseOffset;
            body.MoveRotation(body.rotation * Quaternion.AngleAxis(rotation, Vector3.forward));
        }
    }
}
