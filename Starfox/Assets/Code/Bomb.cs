using UnityEngine;
using System.Collections.Generic;

public class Bomb : MonoBehaviour
{
    public float speed = 60.0f;
    public float fuseTime = 1.0f;
    public float radius = 8.0f;
    public int damage = 40;

    public GameObject explosionPrefab;
    public LayerMask hitLayers;

    bool exploded;
    float elapsedTime;

    void Update()
    {
        transform.Translate(speed * Vector3.forward * Time.deltaTime); // move forward
        elapsedTime += Time.deltaTime;

        // explode after fuse time 
        if (elapsedTime >= fuseTime)
            Explode();
    }

    void OnTriggerEnter(Collider other)
    {   
        // explode on collision
        Explode();
    }

    // both the timer and a collision can trigger the blast
    void Explode()
    {   
        // prevent multiple explosions
        if (exploded) return;
        exploded = true;

        // spawn explosion prefab
        GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        explosion.GetComponent<Explosion>().Setup(radius, Sound.BombExplosion);

        // Multiple colliders can share the same Health component.
        HashSet<Health> damaged = new HashSet<Health>();
        // find colliders inside the blast radius on the selected layers
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius, hitLayers);

        foreach (Collider collider in colliders)
        {
            Health health = collider.GetComponentInParent<Health>();
            // skip repeat hits because Add returns false for duplicates
            if (health != null && damaged.Add(health))
                health.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
