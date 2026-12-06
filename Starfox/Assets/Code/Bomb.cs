using UnityEngine;

public class Bomb : MonoBehaviour
{
    public float speed = 60.0f;
    public float fuseTime = 1.0f;
    public float radius = 8.0f;
    public GameObject explosionPrefab;
    bool exploded = false;
    float timer = 0.0f;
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

    void Explode()
    {
        if (exploded) return;
        exploded = true;
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);
        foreach(Collider collider in colliders) Debug.Log(collider.name);
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        Explode();
    }
}
