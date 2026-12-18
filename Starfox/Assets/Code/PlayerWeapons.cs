using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapons : MonoBehaviour
{
    public GameObject laserPrefab;
    public GameObject bombPrefab;
    public Material purpleLaserMaterial;
    public int LaserLevel = 1;
    public bool LaserMaxed => LaserLevel >= 4;
    public int startBombs = 3;
    // Both weapons use this position and direction as their firing origin.
    public Transform firePoint;
    public float fireDelay = 0.15f;
    float nextFireTime;
    int bombs;

    // Restore the starting loadout at level start and after teleporting or respawning.
    public void ResetWeapons()
    {
        bombs = startBombs;
        LaserLevel = 1;
        nextFireTime = 0f;
    }

    // Each pickup adds one laser level, up to level 4.
    public void UpgradeLaser()
    {
        LaserLevel = Mathf.Min(4, LaserLevel + 1);
    }

    public void AddBomb()
    {
        bombs++;
    }

    public int GetBombs()
    {
        return bombs;
    }

    void Start()
    {
        ResetWeapons();
    }

    // Fires a laser from the player's fire point with a specified offset
    void FireLaser(float offset)
    {
        Vector3 position = firePoint.position + firePoint.right * offset;
        var shot = Instantiate(laserPrefab, position, firePoint.rotation);
        // Damage per shot at levels 1 to 4 is 10, 15, 10 and 15. Levels 3 and 4 fire two shots.
        shot.GetComponent<Laser>().damage = 5 * (LaserLevel - 1) + (LaserLevel < 3 ? 10 : 0);
        // use purple for the stronger single and double shots
        if (LaserLevel == 2 || LaserLevel == 4)
        {
            shot.GetComponent<Renderer>().sharedMaterial = purpleLaserMaterial;
        }
    }

    void Update()
    {
        // Hold the left button to fire whenever the cooldown ends.
        if(Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            if (LaserLevel < 3)
            {
                FireLaser(0f);   
            }
            else
            {
                // fire one shot on each side of the centre
                FireLaser(-0.45f);
                FireLaser(0.45f);
            }
            Sfx.Play(Sound.Laser, 0.55f);
            // both shots share one cooldown
            nextFireTime = Time.time + fireDelay;
        }

        // Launch one bomb per right click while ammo remains.
        if(Mouse.current.rightButton.wasPressedThisFrame && bombs > 0)
        {
            Instantiate(bombPrefab, firePoint.position, firePoint.rotation);
            Sfx.Play(Sound.BombLaunch);
            bombs--;
        }
    }
}
