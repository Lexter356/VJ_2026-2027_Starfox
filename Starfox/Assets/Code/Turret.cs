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
    float nextFireTime = 0.0f;
    GameObject player;

    void OnEnable()
    {
        nextFireTime = 0f;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        if(player != null)
        {
            target = player.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(target == null) return;
        if(Vector3.Distance(transform.position, target.position) <= range && transform.position.z >= target.position.z)
        {
            head.LookAt(target);
            if(Time.time >= nextFireTime)
            {
                // Instantiate the bullet prefab at the muzzle's position and rotation
                GameObject bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
                nextFireTime = Time.time + fireDelay;
            }
        }
    }

    public void Die()
    {
        // Instantiate the explosion prefab at the turret's position with no rotation
        GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        // Set up the explosion
        explosion.GetComponent<Explosion>().Setup(4.0f);
        gameObject.SetActive(false);
    }
}
