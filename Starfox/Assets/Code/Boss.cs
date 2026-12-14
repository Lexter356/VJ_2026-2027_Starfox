using UnityEngine;

public class Boss : MonoBehaviour
{
    public Transform muzzle;
    public EnemyBullet bulletPrefab;
    public Explosion explosionPrefab;
    public float fireDelay = 1.0f;
    public float phase2fireDelay = 1.2f;
    public float moveAmplitude = 10.0f;
    public float moveSpeed = 1.0f;
    public float phase2MoveSpeed = 2.0f;
    public float spreadAngle = 15.0f;
    public float range = 120.0f;
    Transform target;
    Health health;
    float nextFireTime = 0.0f;
    Vector3 startPosition;
    GameObject player;
    float wavePhase = 0f;

    void Awake()
    {
        startPosition = transform.position;
        player = GameObject.FindWithTag("Player");
        if(player != null)
        {
            target = player.transform;
        }
        health = GetComponent<Health>();
    }

    void OnEnable()
    {
        transform.position = startPosition;
        nextFireTime = Time.time + 2.0f;
        wavePhase = 0f;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool phase2 = health.GetHealthFraction() < 0.5f;
        float speed = phase2 ? phase2MoveSpeed : moveSpeed;
        // Move the boss in a sine wave pattern on the x axis
        wavePhase += Time.deltaTime * speed;
        transform.position = startPosition + new Vector3(Mathf.Sin(wavePhase) * moveAmplitude, 0, 0);
        muzzle.LookAt(target);
        if(Time.time >= nextFireTime && Vector3.Distance(transform.position, target.position) <= range)
        {
            // Fire a fan of 5 bullets
            if(phase2)
            {
                Quaternion rotation;
                for(int i = -2; i <= 2; i++)
                {
                    rotation = muzzle.rotation * Quaternion.Euler(0, i * spreadAngle, 0);
                    Instantiate(bulletPrefab, muzzle.position, rotation);
                }
            }
            // Fire a single bullet
            else
            {
                Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
            }
            nextFireTime = Time.time + (phase2 ? phase2fireDelay : fireDelay);
        }
    }

    public void Die()
    {
        // Instantiate the explosion prefab at the boss's position with no rotation
        Explosion explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        // Set up the explosion
        explosion.Setup(15.0f);
        gameObject.SetActive(false);
    }
}
