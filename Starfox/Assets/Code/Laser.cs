using UnityEngine;

// Unity adds a Rigidbody automatically if one is missing
[RequireComponent(typeof(Rigidbody))]
public class Laser : MonoBehaviour
{
    public float speed = 150.0f;
    public int damage = 10;
    Rigidbody body;
    bool spent;
    public GameObject hitEffect;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        Destroy(gameObject, 2f);
    }

    // FixedUpdate is called at a fixed interval and is independent of frame rate
    void FixedUpdate()
    {
        // Avoids a laser hitting the same target twice
        if (spent) return;

        float distance = speed * Time.fixedDeltaTime;
        // Asks: if I moved this far, would I hit something on the way?
        if (body.SweepTest(transform.forward, out RaycastHit hit, distance, QueryTriggerInteraction.Ignore))
            // If a hit is detected, hit the collider
            Hit(hit.collider);
        else
            // If no hit is detected, move the laser forward
            body.MovePosition(body.position + transform.forward * distance);
    }

    // Handle a laser that's created already inside something
    void OnTriggerEnter(Collider other)
    {
        Hit(other);
    }

    // Damages what the laser hit, only once, then destroys the laser
    void Hit(Collider other)
    {
        if (spent) return;
        spent = true;
        Health health = other.GetComponentInParent<Health>();
        if (health != null) health.TakeDamage(damage);
        // Create a hit effect at the point of impact, facing the opposite direction of the laser
        Instantiate(hitEffect, other.ClosestPoint(transform.position), Quaternion.LookRotation(-transform.forward));
        Destroy(gameObject);
    }
}
