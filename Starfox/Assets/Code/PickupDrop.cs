using UnityEngine;

[RequireComponent(typeof(Health))]
public class PickupDrop : MonoBehaviour
{
    public Pickup prefab;
    [Tooltip("Reachable X/Y position in the flight corridor after leaving the enemy.")]
    public Vector2 lane;

    void Awake()
    {
        // Register once. Checkpoints disable and re-enable the same enemy.
        GetComponent<Health>().onDeath.AddListener(Drop);
    }

    // spawn a pickup where the enemy was destroyed
    void Drop()
    {
        // The enemy's Die listener may already have disabled it.
        var player = GameObject.FindWithTag("Player");
        // skip drops behind the player
        if (player == null || transform.position.z < player.transform.position.z) return;
        var item = Instantiate(prefab, transform.position, Quaternion.identity);
        item.Launch(player.transform, lane);
    }
}
