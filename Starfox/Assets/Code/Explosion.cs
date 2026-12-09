using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float duration = 0.4f;
    float growSpeed = 0.0f;
    
    public void Setup(float radius)
    {
        float diameter = radius * 2;
        float startingSize = transform.localScale.x;
        growSpeed = (diameter - startingSize) / duration;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, duration);
    }

    // Update is called once per frame
    void Update()
    {
        // Grow the explosion by growSpeed * Time.deltaTime on all axes
        transform.localScale += Vector3.one * growSpeed * Time.deltaTime;
    }
}
