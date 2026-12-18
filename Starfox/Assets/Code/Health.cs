using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    int currentHealth;
    public float hitCooldown = 0.5f;
    float invulnerableUntil;
    bool dead;
    BarrelRoll barrelRoll;
    public UnityEvent onDeath;
    public UnityEvent onHit;
    public float respawnInvulnerability = 0f;
    public bool invulnerable = false;

    // Only ships with BarrelRoll gain immunity while rolling.
    public bool CanTakeDamage => !dead && Time.time >= invulnerableUntil &&
        (barrelRoll == null || !barrelRoll.isRolling) && !invulnerable;

    // apply damage and notify listeners when a hit lands
    public void TakeDamage(int damage, Sound? hitSound = null)
    {
        if (invulnerable) Sfx.Play(Sound.ShieldHit, 0.7f);
        if (!CanTakeDamage) return;
        currentHealth -= damage;
        // skip the normal hit sound on the final hit
        if (currentHealth > 0)
            Sfx.Play(hitSound ?? (CompareTag("Player") ? Sound.PlayerHit : Sound.EnemyHit));
        onHit.Invoke();
        // block repeated damage during the hit cooldown
        invulnerableUntil = Time.time + hitCooldown;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // return the amount actually restored so the HUD can show it
    public int Heal(int amount)
    {
        if (dead) return 0;
        int previous = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        return currentHealth - previous;
    }

    // restore full health and set how long respawn protection lasts
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        dead = false;
        invulnerableUntil = Time.time + respawnInvulnerability;
    }

    void Die()
    {
        dead = true;
        // let each object handle its own death
        onDeath.Invoke();
    }

    public float GetHealthFraction()
    {
        // use float division so the health bar can show partial values
        return (float)currentHealth / maxHealth;
    }

    void Start()
    {
        barrelRoll = GetComponent<BarrelRoll>();
        currentHealth = maxHealth;
    }
}
