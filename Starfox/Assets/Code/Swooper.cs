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
    bool activated;
    float activatedTime;
    bool hasFired;

    void Awake()
    {
        startPosition = transform.position;
        GameObject player = GameObject.FindWithTag("Player");
        if(player != null)
        {
            target = player.transform;
        }
    }

    // reset the flight path and allow one more shot after respawning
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
        // disable the enemy once it falls behind the player
        if (distance < -20f)
        {
            gameObject.SetActive(false);
            return;
        }

        // start the movement timer when the player comes into range
        if (!activated)
        {
            activated = true;
            activatedTime = Time.time;
        }

        float elapsed = Time.time - activatedTime;
        Vector3 pos = startPosition;
        pos.z -= elapsed * speed;
        // use sine to weave from side to side while flying forward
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
        // Leave the explosion at the impact point and keep the enemy for checkpoint resets.
        Explosion explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        explosion.Setup(3.0f);
        gameObject.SetActive(false);
    }
}
