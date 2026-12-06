using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float growSpeed = 20.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 0.4f);
    }

    // Update is called once per frame
    void Update()
    {
        // Grow the explosion by growSpeed * Time.deltaTime on all axes
        transform.localScale += Vector3.one * growSpeed * Time.deltaTime;
    }
}
