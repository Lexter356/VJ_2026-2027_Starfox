using UnityEngine;

public class Laser : MonoBehaviour
{
    public float speed = 150.0f;
    public int damage = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Destroy the laser after 2 seconds
        Destroy(gameObject, 2f);
    }

    // Update is called once per frame
    void Update()
    {
        // Move the laser by speed * Time.deltaTime on the z axis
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
        // Destroy the laser
        Destroy(gameObject);
    }
}
