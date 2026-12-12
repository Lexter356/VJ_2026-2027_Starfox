using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Pickup : MonoBehaviour
{
    public enum Kind { SupplyRing, LaserUpgrade, Bomb }
    public Kind kind;
    public Transform rim;
    public AudioClip sound;
    public Color messageColor = Color.white;
    public int shieldAmount = 25;

    Transform player;
    SphereCollider trigger;
    Vector3 origin;
    Vector3 destination;
    float age;
    float collectedAt = -1f;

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
        rim.Rotate(0f, 0f, 90f * Time.deltaTime);

        if (collectedAt >= 0f)
        {
            float t = (age - collectedAt) / 0.25f;
            transform.position = Vector3.Lerp(destination, player.position, t);
            transform.localScale = Vector3.one * Mathf.Max(0f, 1f - t * t);
            if (t >= 1f) Destroy(gameObject);
            return;
        }

        if (player.position.z > destination.z + 12f)
        {
            Destroy(gameObject);
            return;
        }

        const float travelTime = 0.4f;
        float progress = Mathf.Clamp01(age / travelTime);
        Vector3 position = Vector3.Lerp(origin, destination, Mathf.SmoothStep(0f, 1f, progress));
        position.y += Mathf.Sin(progress * Mathf.PI) + 0.22f * Mathf.Sin(age * 3f);
        transform.position = position;
        if (!trigger.enabled && age >= travelTime) trigger.enabled = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (collectedAt >= 0f || other.attachedRigidbody == null || other.attachedRigidbody.transform != player) return;

        collectedAt = age;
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
                int previous = weapons.LaserLevel;
                weapons.UpgradeLaser();
                message = previous == 3 ? "LASER MAX" : "LASER LV " + weapons.LaserLevel;
                break;
            default:
                weapons.AddBomb();
                message = "BOMB +1";
                break;
        }

        FindAnyObjectByType<HUD>().ShowPickup(message, messageColor);
        player.GetComponent<AudioSource>().PlayOneShot(sound);
    }
}
