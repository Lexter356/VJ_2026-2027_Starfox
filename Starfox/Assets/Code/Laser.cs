using UnityEngine;

// Unity adds a Rigidbody automatically if one is missing
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class Laser : MonoBehaviour
{
    public float speed = 150.0f;
    public int damage = 10;
    [Min(0f)] public float enemyHitPadding = 0.5f;
    Rigidbody body;
    Vector3 enemyHitExtents;
    int enemyMask;
    bool spent;
    public GameObject hitEffect;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        enemyMask = LayerMask.GetMask("Enemy");
        // use half the collider size in world units for BoxCast
        enemyHitExtents = Vector3.Scale(GetComponent<BoxCollider>().size, transform.lossyScale) * 0.5f;
        // widen the hit area without extending the laser's reach
        enemyHitExtents += new Vector3(enemyHitPadding, enemyHitPadding, 0f);
        Destroy(gameObject, 0.4f);
    }

    // FixedUpdate is called at a fixed interval and is independent of frame rate
    void FixedUpdate()
    {
        // Avoids a laser hitting the same target twice
        if (spent) return;

        // check the whole path for this step so fast shots cannot skip thin targets
        float distance = speed * Time.fixedDeltaTime;
        // Keep direct hits and walls authoritative. Only widen near misses against enemies.
        if (body.SweepTest(transform.forward, out RaycastHit hit, distance, QueryTriggerInteraction.Ignore) ||
            (enemyHitPadding > 0f && Physics.BoxCast(body.position, enemyHitExtents, transform.forward,
                out hit, body.rotation, distance, enemyMask, QueryTriggerInteraction.Ignore)))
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
