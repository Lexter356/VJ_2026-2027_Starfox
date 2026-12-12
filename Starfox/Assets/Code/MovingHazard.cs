using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingHazard : MonoBehaviour
{
    [Tooltip("Travel from the open position to the closed position.")]
    public Vector3 slide;
    [Tooltip("Degrees of rotation per unit of rail travel.")]
    public float spin;
    [Min(1f)] public float cycleLength = 60f;

    Rigidbody body;
    Transform rail;
    Vector3 origin;
    Quaternion initialRotation;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        rail = FindAnyObjectByType<RailMover>().transform;
        origin = body.position;
        initialRotation = body.rotation;
    }

    void FixedUpdate()
    {
        // Rail distance gives the same timing on every approach, including retries.
        float distance = rail.position.z - origin.z;
        if (slide != Vector3.zero)
        {
            float closed = 0.5f + 0.5f * Mathf.Cos(distance * 2f * Mathf.PI / cycleLength);
            body.MovePosition(origin + slide * closed);
        }
        if (spin != 0f)
            body.MoveRotation(initialRotation * Quaternion.AngleAxis(distance * spin, Vector3.forward));
    }
}
