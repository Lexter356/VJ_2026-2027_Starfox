using UnityEngine;

public class Swooper : MonoBehaviour
{
    public float speed = 25f;
    public float weaveAmplitude = 6f;
    public float weaveSpeed = 2f;
    public float activationDistance = 120f;
    public float fireDistance = 60f;
    public EnemyBullet bulletPrefab;
    public Explosion explosionPrefab;
    Transform target;
    Vector3 startPosition;
    bool activated = false;
    float activatedTime = 0f;
    bool hasFired = false;

    void Awake()
    {
        startPosition = transform.position;
        GameObject player = GameObject.FindWithTag("Player");
        if(player != null)
        {
            target = player.transform;
        }
    }

    void OnEnable()
    {
        transform.position = startPosition;
        activated = false;
        hasFired = false;
    }

    void Update()
    {
        if (target == null) return;

        float distance = transform.position.z - target.position.z;
        if (distance > activationDistance) return;
        if (distance < -20f)
        {
            gameObject.SetActive(false);
            return;
        }

        if (!activated)
        {
            activated = true;
            activatedTime = Time.time;
        }

        float elapsed = Time.time - activatedTime;
        Vector3 pos = startPosition;
        pos.z -= elapsed * speed;
        pos.x += Mathf.Sin(elapsed * weaveSpeed) * weaveAmplitude;
        transform.position = pos;

        // Only fires while the Swooper is still ahead of the player and within the fire distance
        Vector3 toPlayer = target.position - pos;
        if (!hasFired && toPlayer.z < 0f && -toPlayer.z <= fireDistance)
        {
            Instantiate(bulletPrefab, pos, Quaternion.LookRotation(toPlayer));
            hasFired = true;
        }
    }

    public void Die()
    {
        // Instantiate the explosion prefab at the swooper's position with no rotation
        Explosion explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        // Set up the explosion
        explosion.Setup(3.0f);
        gameObject.SetActive(false);
    }
}
