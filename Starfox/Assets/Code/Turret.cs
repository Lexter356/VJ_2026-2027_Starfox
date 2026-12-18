using UnityEngine;

public class Turret : MonoBehaviour
{
    public Transform head;
    public Transform muzzle;
    public GameObject bulletPrefab;
    public GameObject explosionPrefab;
    public float fireDelay = 1.5f;
    public float range = 80.0f;
    Transform target;
    float nextFireTime;

    // clear the firing cooldown when the turret respawns
    void OnEnable()
    {
        nextFireTime = 0f;
    }

    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if(player != null)
        {
            target = player.transform;
        }
    }

    void Update()
    {
        if(target == null) return;
        // Track the player only while in range and before they pass the turret.
        if(Vector3.Distance(transform.position, target.position) <= range && transform.position.z >= target.position.z)
        {
            // keep aiming between shots
            head.LookAt(target);
            if(Time.time >= nextFireTime)
            {
                // Fire in the direction the muzzle is currently pointing.
                Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
                nextFireTime = Time.time + fireDelay;
            }
        }
    }

    public void Die()
    {
        // Spawn the effect separately so disabling the turret won't hide it.
        GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        explosion.GetComponent<Explosion>().Setup(4.0f);
        gameObject.SetActive(false);
    }
}
