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
    // Current phase from the health fraction: 1 above 50%, 2 down to 25%, 3 below
    int Phase => health.GetHealthFraction() <= 0.25f ? 3 : health.GetHealthFraction() <= 0.5f ? 2 : 1;
    // Extra offset added to the position during the dash (phase 3)
    Vector3 dashOffset = Vector3.zero;
    public float dashDistance = 30f;
    
    // The core is shielded while any arm is still alive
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
            // Wait between shots. The muzzle keeps re-aiming at the player
            yield return new WaitForSeconds(0.15f);
        }
    }

    // Fan attack. 5 bullets horizontally spread out, around the aim direction
    IEnumerator Fan()
    {
        // Fires all 5 at once, so no waiting is needed
        for(int i = -2; i <= 2; i++)
        {
            // Rotate the aim i * spreadAngle degrees around the muzzle's own up axis (-30, -15, 0, 15, 30)
            Quaternion rotation = muzzle.rotation * Quaternion.Euler(0, i * spreadAngle, 0);
            Instantiate(bulletPrefab, muzzle.position, rotation);
        }
        yield break;
    }

    // Ring attack. "count" bullets in a cone around the aim, an expanding ring the player
    // dodges by staying in the safe centre or flying outside it
    // Offset rotates the whole ring (used by Spiral); telegraph = glow before firing
    IEnumerator Ring(int count, float offset, bool telegraph)
    {
        if(telegraph) yield return StartCoroutine(Charge(0.5f));
        // The cone's width is 12 degrees, so the bullets are spread out in a cone around the aim direction
        float coneAngle = 12f;
        for(int i = 0; i < count; i++)
        {
            // Read right to left: tilt outward by coneAngle, point along the aim,
            // then spin around the aim line to this bullet's slot in the circle
            Quaternion rotation = Quaternion.AngleAxis(i * 360f / count + offset, muzzle.forward) * muzzle.rotation * Quaternion.Euler(coneAngle, 0, 0);
            Instantiate(bulletPrefab, muzzle.position, rotation);
        }
        yield break;
    }

    // Spiral attack. Several rings in a row, each rotated a bit more than the last
    IEnumerator Spiral()
    {
        // One telegraph for the whole spiral, not one per wave
        yield return StartCoroutine(Charge(0.5f));
        for(int wave = 0; wave < 5; wave++)
        {
            // Fire this wave's ring rotated a bit more; Ring fires instantly, so no need to wait for it
            StartCoroutine(Ring(12, wave * 15f, false));
            yield return new WaitForSeconds(0.2f);
        }
        yield break;
    }

    // Forever picks the next attack for the current phase,
    // waits for it to finish, then pauses before the next one
    IEnumerator AttackLoop()
    {
        // Give the player a moment when the boss appears or respawns
        yield return new WaitForSeconds(2.0f);
        // Counting index of the attack to determine which one to use next
        int attackIndex = 0;
        // Runs until the boss is disabled (death or respawn reset); OnEnable starts a new loop
        while (true)
        {
            // Only attack if the player is within range
            if(Vector3.Distance(transform.position, target.position) <= range)
            {
                // Pick the next attack based on the current phase and the attack index
                // % turns the counter into 0,1,0,1... or 0,1,2,0,1,2... so each phase cycles its own list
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
            // Always wait, even out of range: a loop with no yield would freeze Unity
            yield return new WaitForSeconds(attackPause);
        }
    }

    // Glowing sphere telegraphs the next attack
    IEnumerator Charge(float duration)
    {
        charge.gameObject.SetActive(true);
        for(float t = 0f; t < duration; t += Time.deltaTime)
        {
            // Grow from 0 to chargeSize over the duration (t / duration goes 0 -> 1)
            charge.localScale = Vector3.one * Mathf.Lerp(0f, chargeSize, t / duration);
            yield return null;
        }
        charge.gameObject.SetActive(false);
    }

    // Flashes the boss white for a short time to indicate it was hit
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

    // Smoothly moves the dash offset from fromZ to toZ (Update adds it to the position)
    IEnumerator MoveDash(float fromZ, float toZ, float duration)
    {
        for(float t = 0f; t < duration; t += Time.deltaTime)
        {
            dashOffset.z = Mathf.Lerp(fromZ, toZ, t / duration);
            yield return null;
        }
        // The loop stops just before the end: snap exactly to the target
        dashOffset.z = toZ;
    }

    // Dash. Warn, lunge towards the player, fire a ring up close, then slowly retreat
    IEnumerator Dash()
    {
        // Longer warning: this is the most dangerous attack
        yield return StartCoroutine(Charge(0.6f));
        // Fast lunge; negative Z is towards the player
        yield return StartCoroutine(MoveDash(0f, -dashDistance, 0.4f));
        // Fire up close (already telegraphed), then pause at the closest point
        StartCoroutine(Ring(12, 0f, false));
        yield return new WaitForSeconds(0.3f);
        // Slower retreat: the window for the player to punish it
        yield return StartCoroutine(MoveDash(-dashDistance, 0f, 0.8f));
    }

    // Restarts the flash. Stop only the previous flash (kept in flashCoroutine) so hits never overlap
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
        // Save each body part's colour so the flash can restore it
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
        // Disabling stops all coroutines, so start the attack loop again
        StartCoroutine(AttackLoop());
        // Clean up anything left from an interrupted telegraph or flash
        charge.gameObject.SetActive(false);
        for(int i = 0; i < bodyRenderers.Length; i++)
        {
            bodyRenderers[i].material.color = originalColors[i];
        }
        // Revive the arms too: TeleportTo only revives direct children of Enemies
        foreach(Health arm in arms)
        {
            arm.gameObject.SetActive(true);
            arm.ResetHealth();
        }
        // Start back at the normal distance if it was disabled mid-dash
        dashOffset = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        // Shield the core while an arm is alive
        health.invulnerable = ArmsAlive();
        float speed = Phase >= 2 ? phase2MoveSpeed : moveSpeed;
        // Move the boss in a sine wave pattern on the x axis
        wavePhase += Time.deltaTime * speed;
        transform.position = startPosition + new Vector3(Mathf.Sin(wavePhase) * moveAmplitude, 0, 0) + dashOffset;
        // Keep aiming at the player every frame, also during attacks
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
