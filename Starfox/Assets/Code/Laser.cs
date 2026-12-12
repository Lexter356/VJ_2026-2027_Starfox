using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Laser : MonoBehaviour
{
    public float speed = 150.0f;
    public int damage = 10;

    Rigidbody body;
    bool spent;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        Destroy(gameObject, 2f);
    }

    void FixedUpdate()
    {
        if (spent) return;

        // Sweep solid targets between physics steps. Pickup triggers must let shots through.
        float distance = speed * Time.fixedDeltaTime;
        if (body.SweepTest(transform.forward, out RaycastHit hit, distance, QueryTriggerInteraction.Ignore))
            Hit(hit.collider);
        else
            body.MovePosition(body.position + transform.forward * distance);
    }

    void OnTriggerEnter(Collider other)
    {
        // Also handle a shot that starts inside a collider.
        Hit(other);
    }

    void Hit(Collider other)
    {
        // Destroy is deferred, so a wing and hull can both report the same shot.
        if (spent) return;
        spent = true;
        Health health = other.GetComponentInParent<Health>();
        if (health != null) health.TakeDamage(damage);
        Destroy(gameObject);
    }
}
