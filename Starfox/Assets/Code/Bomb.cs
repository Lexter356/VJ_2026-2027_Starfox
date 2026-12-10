using UnityEngine;

public class Bomb : MonoBehaviour
{
    public float speed = 60.0f;
    public float fuseTime = 1.0f;
    public float radius = 8.0f;
    public GameObject explosionPrefab;
    bool exploded = false;
    float timer = 0.0f;
    public int damage = 40;
    public LayerMask hitLayers;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = fuseTime;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            Explode();
        }
    }

    // Explode the bomb and apply damage to all objects within the explosion radius
    void Explode()
    {
        // Prevent multiple explosions
        if (exploded) return;
        exploded = true;
        // Instantiate the explosion prefab at the bomb's position with no rotation
        GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        // Set up the explosion
        explosion.GetComponent<Explosion>().Setup(radius);
        // Get all colliders within the explosion radius
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius, hitLayers);
        // Apply damage to all objects with a Health component within the explosion radius
        foreach(Collider collider in colliders)
        {
            // Apply damage to the other object
            Health health = collider.GetComponentInParent<Health>();
            if(health != null)
            {
                health.TakeDamage(damage);
            }
        }
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        Explode();
    }
}
