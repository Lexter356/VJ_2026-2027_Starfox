using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    int currentHealth = 0;
    public float hitCooldown = 0.5f;
    float invulnerableUntil = 0.0f;
    bool dead = false;
    BarrelRoll barrelRoll;
    public UnityEvent onDeath;
    public UnityEvent onHit;
    public float respawnInvulnerability = 0f;
    public bool invulnerable = false;

    public bool CanTakeDamage => !dead && Time.time >= invulnerableUntil &&
        (barrelRoll == null || !barrelRoll.isRolling) && !invulnerable;

    public void TakeDamage(int damage, Sound? hitSound = null)
    {
        if (invulnerable) Sfx.Play(Sound.ShieldHit, 0.7f);
        if (!CanTakeDamage) return;
        currentHealth -= damage;
        if (currentHealth > 0)
            Sfx.Play(hitSound ?? (CompareTag("Player") ? Sound.PlayerHit : Sound.EnemyHit));
        onHit.Invoke();
        invulnerableUntil = Time.time + hitCooldown;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public int Heal(int amount)
    {
        if (dead) return 0;
        int previous = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        return currentHealth - previous;
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        dead = false;
        invulnerableUntil = Time.time + respawnInvulnerability;
    }

    void Die()
    {
        dead = true;
        onDeath.Invoke();
    }

    public float GetHealthFraction()
    {
        return (float)currentHealth / (float)maxHealth;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        barrelRoll = GetComponent<BarrelRoll>();
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
