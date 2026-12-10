using UnityEngine;

public class ShipCollision : MonoBehaviour
{
    public int collisionDamage = 20;
    Health health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<Health>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Obstacles") || other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            health.TakeDamage(collisionDamage);
        }
    }
}
