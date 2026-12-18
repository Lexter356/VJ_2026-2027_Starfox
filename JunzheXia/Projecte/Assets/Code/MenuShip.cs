using UnityEngine;

public class MenuShip : MonoBehaviour
{
    // Rotation speed in degrees per second
    public float spinSpeed = 30.0f;
    // How far the ship moves up and down, and how fast
    public float bobHeight = 0.2f;
    public float bobSpeed = 1.5f;
    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    // spin the ship while it moves up and down
    void Update()
    {
        // turn around the ship's own Y axis
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
        // Always offset from the start position, so the ship never drifts away
        float height = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.localPosition = startPosition + Vector3.up * height;
    }
}
