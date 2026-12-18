using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 40.0f;
    public int damage = 10;

    void Start()
    {
        // play the firing sound when the bullet spawns
        Sfx.Play(Sound.EnemyShoot, 0.6f);
        // Remove missed shots after 4 seconds.
        Destroy(gameObject, 4f);
    }

    void Update()
    {
        // Move along the bullet's local Z axis, set by its launch rotation.
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // A child collider can belong to a ship with Health on its parent.
        Health health = other.GetComponentInParent<Health>();
        if(health != null)
        {
            // let Health check if the player is still invincible
            health.TakeDamage(damage);
        }
        // The bullet also disappears on contact with obstacles without Health.
        Destroy(gameObject);
    }
}
