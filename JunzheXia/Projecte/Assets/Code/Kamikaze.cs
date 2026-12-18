using UnityEngine;

[RequireComponent(typeof(Health), typeof(Rigidbody))]
public class Kamikaze : MonoBehaviour
{
    [Min(1f)] public float activationDistance = 64f;
    [Min(0.1f)] public float warningTime = 0.9f;
    [Min(1f)] public float chargeSpeed = 32f;
    [Min(1f)] public float lateralSpeed = 20f;
    public int impactDamage = 20;
    public Mesh activeMesh;
    public Material activeMaterial;
    public Explosion explosionPrefab;

    Rigidbody body;
    Transform player;
    Vector3 startPosition;
    MeshFilter model;
    MeshRenderer modelRenderer;
    Mesh idleMesh;
    Material idleMaterial;
    Vector2 lockedLane;
    float warningElapsed;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
        model = GetComponentInChildren<MeshFilter>();
        modelRenderer = model.GetComponent<MeshRenderer>();
        idleMesh = model.sharedMesh;
        idleMaterial = modelRenderer.sharedMaterial;
        var ship = GameObject.FindWithTag("Player");
        if (ship != null) player = ship.transform;
    }

    // put the drone back in its idle state after a checkpoint reset
    void OnEnable()
    {
        body.position = startPosition;
        warningElapsed = 0f;
        SetModel(idleMesh, idleMaterial);
    }

    void SetModel(Mesh mesh, Material material)
    {
        model.sharedMesh = mesh;
        modelRenderer.sharedMaterial = material;
        // MagicaVoxel exports each state with its origin at the base of its canvas.
        model.transform.localPosition = -Vector3.Scale(mesh.bounds.center, model.transform.localScale);
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector3 position = body.position;
        float distance = position.z - player.position.z;
        if (distance > activationDistance) return;
        // disable the drone once it is far behind the player
        if (distance < -15f)
        {
            gameObject.SetActive(false);
            return;
        }

        float dt = Time.fixedDeltaTime;
        if (warningElapsed < warningTime)
        {
            // switch models and play the warning only once
            if (warningElapsed == 0f)
            {
                SetModel(activeMesh, activeMaterial);
                Sfx.Play(Sound.KamikazeWarning);
            }
            warningElapsed += dt;
            // save the player's X and Y when the warning ends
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
        // give larger drones a bigger explosion
        float effectRadius = 2.5f * Mathf.Abs(transform.localScale.x);
        Instantiate(explosionPrefab, body.position, Quaternion.identity).Setup(effectRadius);
        gameObject.SetActive(false);
    }
}
