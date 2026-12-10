using UnityEngine;

public class Swooper : MonoBehaviour
{
    public float speed = 25f;
    public float weaveAmplitude = 6f;
    public float weaveSpeed = 2f;
    public float activationDistance = 120f;
    public float fireDistance = 60f;
    public EnemyBullet bulletPrefab;
    public Explosion explosionPrefab;
    Transform target;
    Vector3 startPosition;
    bool activated = false;
    float activatedTime = 0f;
    bool hasFired = false;

    void Awake()
    {
        startPosition = transform.position;
        GameObject player = GameObject.FindWithTag("Player");
        if(player != null)
        {
            target = player.transform;
        }
    }

    void OnEnable()
    {
        activated = false;
        hasFired = false;
    }

    void OnDisable()
    {
        transform.position = startPosition;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(target == null)
        {
            return;
        }
        if (!activated)
        {
            // Check if the swooper is within activation distance of the player
            if(transform.position.z - target.position.z <= activationDistance)
            {
                activated = true;
                activatedTime = Time.time;
            }
            else return;
        }
        else
        {
            // Move the swooper towards the player with a sine wave pattern on the x axis
            float zmovement = speed * Time.deltaTime;
            float xmovement = Mathf.Sin((Time.time - activatedTime) * weaveSpeed) * weaveAmplitude;
            Vector3 pos = transform.position;
            pos.z -= zmovement;
            pos.x = startPosition.x + xmovement;
            transform.position = pos;
            // Check if the swooper is within firing distance of the player
            if(!hasFired && transform.position.z - target.position.z <= fireDistance)
            {
                // Fire a bullet towards the player
                Instantiate(bulletPrefab, transform.position, Quaternion.LookRotation(target.position - transform.position));
                hasFired = true;
            }
        }

        // Deactivate the swooper if it has moved past the player
        if(transform.position.z < target.position.z - 20f)
        {
            gameObject.SetActive(false);
        }
    }

    public void Die()
    {
        // Instantiate the explosion prefab at the swooper's position with no rotation
        Explosion explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        // Set up the explosion
        explosion.Setup(3.0f);
        gameObject.SetActive(false);
    }
}
