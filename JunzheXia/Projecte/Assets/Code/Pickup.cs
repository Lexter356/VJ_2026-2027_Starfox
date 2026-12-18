using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Pickup : MonoBehaviour
{
    public enum Kind { SupplyRing, LaserUpgrade, Bomb }
    public Kind kind;
    public Color messageColor = Color.white;
    public int shieldAmount = 25;
    public ParticleSystem burstPrefab;

    Transform player;
    SphereCollider trigger;
    Vector3 origin;
    Vector3 destination;
    float age;
    float collectedAt = -1f;

    // move the drop from the enemy to its assigned lane
    public void Launch(Transform ship, Vector2 lane)
    {
        player = ship;
        origin = transform.position;
        // A point-blank kill should still leave time to steer into the drop.
        destination = new Vector3(lane.x, lane.y, Mathf.Max(origin.z, ship.position.z + 24f));
        trigger = GetComponent<SphereCollider>();
        trigger.enabled = false;
    }

    void Update()
    {
        if (player == null) return;
        age += Time.deltaTime;

        // Spin the item slowly so it reads as a collectible
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);

        // shrink the item as it flies towards the ship
        if (collectedAt >= 0f)
        {
            float t = (age - collectedAt) / 0.25f;
            transform.position = Vector3.Lerp(destination, player.position, t);
            transform.localScale = Vector3.one * Mathf.Max(0f, 1f - t * t);
            if (t >= 1f) Destroy(gameObject);
            return;
        }

        // remove pickups the player has already passed
        if (player.position.z > destination.z + 12f)
        {
            Destroy(gameObject);
            return;
        }

        // wait until the item reaches its lane before allowing collection
        if (!trigger.enabled)
        {
            const float travelTime = 0.4f;
            // slow down at both ends of the movement
            float progress = Mathf.SmoothStep(0f, 1f, age / travelTime);
            transform.position = Vector3.Lerp(origin, destination, progress);
            if (age >= travelTime) trigger.enabled = true;
        }
    }

    // give the player the reward once and show it on the HUD
    void OnTriggerEnter(Collider other)
    {
        if (collectedAt >= 0f || other.attachedRigidbody == null || other.attachedRigidbody.transform != player) return;

        collectedAt = age;
        Sfx.Play(Sound.Pickup);
        destination = transform.position;
        trigger.enabled = false;
        PlayerWeapons weapons = player.GetComponent<PlayerWeapons>();
        string message;
        switch (kind)
        {
            case Kind.SupplyRing:
                int restored = player.GetComponent<Health>().Heal(shieldAmount);
                message = restored == 0 ? "SHIELD FULL" : "SHIELD +" + restored;
                break;
            case Kind.LaserUpgrade:
                weapons.UpgradeLaser();
                message = weapons.LaserMaxed ? "LASER MAX" : "LASER LV " + weapons.LaserLevel;
                break;
            default:
                weapons.AddBomb();
                message = "BOMB +1";
                break;
        }

        FindAnyObjectByType<HUD>().ShowPickup(message, messageColor);

        // attach the particles to the ship so they move with it
        ParticleSystem burst = Instantiate(burstPrefab, transform.position, Quaternion.identity, player);
        var main = burst.main;
        main.startColor = messageColor;
    }
}
