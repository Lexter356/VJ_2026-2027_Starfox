using UnityEngine;

public class ShipCollision : MonoBehaviour
{
    public int collisionDamage = 20;
    public Transform view;
    Health health;
    PlayerController movement;
    Vector3 cameraRest;
    float shakeRemaining;
    const float ShakeDuration = 0.25f;
    const float ShakeStrength = 0.3f;

    void Awake()
    {
        health = GetComponent<Health>();
        // start the camera shake whenever the ship takes damage
        health.onHit.AddListener(() => shakeRemaining = ShakeDuration);
        movement = GetComponent<PlayerController>();
        cameraRest = view.localPosition;
    }

    // Stop the shake and the push
    public void ResetImpact()
    {
        movement.SetKnockback(Vector2.zero);
        shakeRemaining = 0f;
        view.localPosition = cameraRest;
    }

    // Moves the camera to a random point in a circle around the rest position
    // The shake gets weaker as time passes
    void LateUpdate()
    {
        if (shakeRemaining <= 0f || Time.deltaTime == 0f) return;
        shakeRemaining = Mathf.Max(0f, shakeRemaining - Time.deltaTime);
        float strength = ShakeStrength * shakeRemaining / ShakeDuration;
        view.localPosition = cameraRest + (Vector3)Random.insideUnitCircle * strength;
    }


    // allow another hit after the cooldown if the ship is still touching the object
    void OnTriggerStay(Collider other)
    {
        // Skips everything while you're invincible or if the other object is a kamikaze
        if (!health.CanTakeDamage || other.TryGetComponent<Kamikaze>(out _)) return;

        if (other.CompareTag("Obstacles"))
        {
            // Reflect toward the nearest edge in the flight plane, never along the rail
            Bounds bounds = other.bounds;
            Vector3 offset = transform.position - bounds.center;
            // compare how far the ship overlaps the obstacle on X and Y
            bool side = bounds.extents.x - Mathf.Abs(offset.x) < bounds.extents.y - Mathf.Abs(offset.y);
            Vector2 direction = side ? Vector2.right * Mathf.Sign(offset.x) : Vector2.up * Mathf.Sign(offset.y);
            movement.SetKnockback(direction * 16f);
        }
        else if (other.gameObject.layer != LayerMask.NameToLayer("Enemy")) return;

        health.TakeDamage(collisionDamage, Sound.Collision);
    }
}
