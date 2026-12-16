using UnityEngine;

public class Explosion : MonoBehaviour
{
    // Duration of the flash effect
    public float flashDuration = 0.25f;
    float growSpeed = 0.0f;
    public Transform flash;
    // Lifetime of the explosion prefab before it is destroyed
    public float lifeTime = 1.5f;
    // Blast radius the prefab was designed for (scale 1)
    const float designedRadius = 4f;
    
    // The prefab is designed for a blast of radius designedRadius. Other sizes are the same explosion, scaled
    public void Setup(float radius, Sound sound = Sound.EnemyExplosion)
    {
        Sfx.Play(sound);
        // Scale compared to the designed radius
        transform.localScale = Vector3.one * (radius / designedRadius);
        // The flash grows to 8 local units,that is 2 × radius in the world
        growSpeed = (2 * designedRadius - flash.localScale.x) / flashDuration;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Longer than the flash so the smoke has time to fade out
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        // Grow the flash until it reaches the full blast size, then hide it; the particles keep playing
        if(flash.gameObject.activeSelf)
        {
            flash.localScale += Vector3.one * growSpeed * Time.deltaTime;
            if(flash.localScale.x >= 2 * designedRadius)
            {
                flash.gameObject.SetActive(false);
            }
        }
    }
}
