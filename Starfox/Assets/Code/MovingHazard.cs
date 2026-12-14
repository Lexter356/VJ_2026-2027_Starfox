using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingHazard : MonoBehaviour
{
    public enum Motion { Vertical, Rotate, VerticalAndRotate, Horizontal }

    public Motion motion = Motion.Vertical;
    [Min(0f)] public float amplitude = 5f;
    [Min(0.1f)] public float period = 2f;
    [Tooltip("Degrees per second around the Z axis. Use a negative value to reverse direction.")]
    public float rotationSpeed = 90f;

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
            float offset = amplitude * Mathf.Sin(2f * Mathf.PI * Time.fixedTime / period);
            Vector3 axis = motion == Motion.Horizontal ? Vector3.right : Vector3.up;
            body.MovePosition(origin + axis * offset);
        }

        if (motion == Motion.Rotate || motion == Motion.VerticalAndRotate)
        {
            float angle = rotationSpeed * Time.fixedDeltaTime;
            body.MoveRotation(body.rotation * Quaternion.AngleAxis(angle, Vector3.forward));
        }
    }
}
