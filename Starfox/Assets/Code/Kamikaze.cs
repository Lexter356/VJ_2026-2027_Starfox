using UnityEngine;

[RequireComponent(typeof(Health), typeof(Rigidbody))]
public class Kamikaze : MonoBehaviour
{
    [Min(1f)] public float activationDistance = 64f;
    [Min(0.1f)] public float warningTime = 0.9f;
    [Min(1f)] public float chargeSpeed = 32f;
    [Min(1f)] public float lateralSpeed = 20f;
    public int impactDamage = 20;
    public Material activeMaterial;
    public Explosion explosionPrefab;

    Rigidbody body;
    Transform player;
    Vector3 startPosition;
    Renderer model;
    Material idleMaterial;
    Vector2 lockedLane;
    float warningElapsed;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
        model = GetComponentInChildren<Renderer>();
        idleMaterial = model.sharedMaterial;
        var ship = GameObject.FindWithTag("Player");
        if (ship != null) player = ship.transform;
    }

    void OnEnable()
    {
        body.position = startPosition;
        warningElapsed = 0f;
        model.sharedMaterial = idleMaterial;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector3 position = body.position;
        float distance = position.z - player.position.z;
        if (distance > activationDistance) return;
        if (distance < -15f)
        {
            gameObject.SetActive(false);
            return;
        }

        float dt = Time.fixedDeltaTime;
        if (warningElapsed < warningTime)
        {
            if (warningElapsed == 0f) model.sharedMaterial = activeMaterial;
            warningElapsed += dt;
            if (warningElapsed >= warningTime) lockedLane = player.position;
            return;
        }

        // Never retarget during the dash. A sidestep after the warning is safe.
        Vector2 lane = Vector2.MoveTowards(position, lockedLane, lateralSpeed * dt);
        body.MovePosition(new Vector3(lane.x, lane.y, position.z - chargeSpeed * dt));
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled || other.attachedRigidbody == null || other.attachedRigidbody.transform != player) return;

        // A lethal hit can immediately revive this drone at the checkpoint.
        Die();
        player.GetComponent<Health>().TakeDamage(impactDamage);
    }

    public void Die()
    {
        if (!gameObject.activeSelf) return;
        Instantiate(explosionPrefab, body.position, Quaternion.identity).Setup(2.5f);
        gameObject.SetActive(false);
    }
}
