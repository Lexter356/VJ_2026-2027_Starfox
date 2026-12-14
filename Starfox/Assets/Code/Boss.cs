using UnityEngine;
using System.Collections;

public class Boss : MonoBehaviour
{
    public Transform muzzle;
    public EnemyBullet bulletPrefab;
    public Explosion explosionPrefab;
    public float moveAmplitude = 10.0f;
    public float moveSpeed = 1.0f;
    public float phase2MoveSpeed = 2.0f;
    public float spreadAngle = 15.0f;
    public float range = 120.0f;
    public float attackPause = 1.0f;
    public Transform charge;
    public float chargeSize = 3.0f;
    public Renderer[] bodyRenderers;
    public Color flashColor = Color.white;
    public Health[] arms;
    Color[] originalColors;
    Coroutine flashCoroutine;
    Transform target;
    Health health;
    Vector3 startPosition;
    GameObject player;
    float wavePhase = 0f;
    int Phase => health.GetHealthFraction() <= 0.25f ? 3 : health.GetHealthFraction() <= 0.5f ? 2 : 1;
    Vector3 dashOffset = Vector3.zero;
    public float dashDistance = 30f;
    
    bool ArmsAlive()
    {
        foreach(Health arm in arms)
        {
            if(arm.gameObject.activeSelf) return true;
        }
        return false;
    }
    
    // Burst attack
    IEnumerator Burst()
    {
        for(int i = 0; i < 5; i++)
        {
            Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
            yield return new WaitForSeconds(0.15f);
        }
    }

    // Fan attack
    IEnumerator Fan()
    {
        for(int i = -2; i <= 2; i++)
        {
            Quaternion rotation = muzzle.rotation * Quaternion.Euler(0, i * spreadAngle, 0);
            Instantiate(bulletPrefab, muzzle.position, rotation);
        }
        yield break;
    }

    // Ring attack
    IEnumerator Ring(int count, float offset, bool telegraph)
    {
        if(telegraph) yield return StartCoroutine(Charge(0.5f));
        float coneAngle = 12f;
        for(int i = 0; i < count; i++)
        {
            Quaternion rotation = Quaternion.AngleAxis(i * 360f / count + offset, muzzle.forward) * muzzle.rotation * Quaternion.Euler(coneAngle, 0, 0);
            Instantiate(bulletPrefab, muzzle.position, rotation);
        }
        yield break;
    }

    // Spiral attack
    IEnumerator Spiral()
    {
        yield return StartCoroutine(Charge(0.5f));
        for(int wave = 0; wave < 5; wave++)
        {
            StartCoroutine(Ring(12, wave * 15f, false));
            yield return new WaitForSeconds(0.2f);
        }
        yield break;
    }

    IEnumerator AttackLoop()
    {
        yield return new WaitForSeconds(2.0f);
        int attackIndex = 0;
        while (true)
        {
            if(Vector3.Distance(transform.position, target.position) <= range)
            {
                if(Phase == 1)
                {
                    if(attackIndex % 2 == 0) yield return StartCoroutine(Burst());
                    else yield return StartCoroutine(Fan());
                }
                else if(Phase == 2)
                {
                    if(attackIndex % 3 == 0) yield return StartCoroutine(Burst());
                    else if(attackIndex % 3 == 1) yield return StartCoroutine(Fan());
                    else yield return StartCoroutine(Ring(12, 0f, true));
                }
                else
                {
                    if(attackIndex % 3 == 0) yield return StartCoroutine(Spiral());
                    else if(attackIndex % 3 == 1) yield return StartCoroutine(Ring(12, 0f, true));
                    else yield return StartCoroutine(Dash());
                }
                attackIndex++;
            }
            yield return new WaitForSeconds(attackPause);
        }
    }

    IEnumerator Charge(float duration)
    {
        charge.gameObject.SetActive(true);
        for(float t = 0f; t < duration; t += Time.deltaTime)
        {
            charge.localScale = Vector3.one * Mathf.Lerp(0f, chargeSize, t / duration);
            yield return null;
        }
        charge.gameObject.SetActive(false);
    }

    IEnumerator FlashRoutine()
    {
        for(int i = 0; i < bodyRenderers.Length; i++)
        {
            bodyRenderers[i].material.color = flashColor;
        }
        yield return new WaitForSeconds(0.08f);
        for(int i = 0; i < bodyRenderers.Length; i++)
        {
            bodyRenderers[i].material.color = originalColors[i];
        }
    }

    IEnumerator MoveDash(float fromZ, float toZ, float duration)
    {
        for(float t = 0f; t < duration; t += Time.deltaTime)
        {
            dashOffset.z = Mathf.Lerp(fromZ, toZ, t / duration);
            yield return null;
        }
        dashOffset.z = toZ;
    }

    IEnumerator Dash()
    {
        yield return StartCoroutine(Charge(0.6f));
        yield return StartCoroutine(MoveDash(0f, -dashDistance, 0.4f));
        StartCoroutine(Ring(12, 0f, false));
        yield return new WaitForSeconds(0.3f);
        yield return StartCoroutine(MoveDash(-dashDistance, 0f, 0.8f));
    }

    public void Flash()
    {
        if(flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    void Awake()
    {
        startPosition = transform.position;
        player = GameObject.FindWithTag("Player");
        if(player != null)
        {
            target = player.transform;
        }
        health = GetComponent<Health>();
        originalColors = new Color[bodyRenderers.Length];
        for(int i = 0; i < bodyRenderers.Length; i++)
        {
            originalColors[i] = bodyRenderers[i].material.color;
        }
    }

    void OnEnable()
    {
        transform.position = startPosition;
        wavePhase = 0f;
        StartCoroutine(AttackLoop());
        charge.gameObject.SetActive(false);
        for(int i = 0; i < bodyRenderers.Length; i++)
        {
            bodyRenderers[i].material.color = originalColors[i];
        }
        foreach(Health arm in arms)
        {
            arm.gameObject.SetActive(true);
            arm.ResetHealth();
        }
        dashOffset = Vector3.zero;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        health.invulnerable = ArmsAlive();
        float speed = Phase >= 2 ? phase2MoveSpeed : moveSpeed;
        // Move the boss in a sine wave pattern on the x axis
        wavePhase += Time.deltaTime * speed;
        transform.position = startPosition + new Vector3(Mathf.Sin(wavePhase) * moveAmplitude, 0, 0) + dashOffset;
        muzzle.LookAt(target);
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
