using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 40.0f;
    public int damage = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Sfx.Play(Sound.EnemyShoot, 0.6f);
        // Destroy the bullet after 4 seconds
        Destroy(gameObject, 4f);
    }

    // Update is called once per frame
    void Update()
    {
        // Move the bullet by speed * Time.deltaTime on the z axis
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Apply damage to the other object
        Health health = other.GetComponentInParent<Health>();
        if(health != null)
        {
            health.TakeDamage(damage);
        }
        // Destroy the bullet
        Destroy(gameObject);
    }
}
