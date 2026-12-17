using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapons : MonoBehaviour
{
    // The laser prefab to instantiate when firing
    public GameObject laserPrefab;
    public GameObject bombPrefab;
    public Material purpleLaserMaterial;
    public int LaserLevel = 1;
    public bool LaserMaxed => LaserLevel >= 4;
    public int startBombs = 3;
    // The point from which the laser will be fired
    public Transform firePoint;
    public float fireDelay = 0.15f;
    float nextFireTime = 0f;
    int bombs = 0;

    // Resets the player's weapons to their initial state
    public void ResetWeapons()
    {
        bombs = startBombs;
        LaserLevel = 1;
        nextFireTime = 0f;
    }

    // Upgrades the player's laser weapon, increasing its level by 1, up to a maximum of 4
    public void UpgradeLaser()
    {
        LaserLevel = Mathf.Min(4, LaserLevel + 1);
    }

    // Adds a bomb to the player's inventory, increasing the bomb count by 1
    public void AddBomb()
    {
        bombs++;
    }

    // Returns the number of bombs the player has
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
        shot.GetComponent<Laser>().damage = 5 * (LaserLevel - 1) + (LaserLevel < 3 ? 10 : 0);
        if (LaserLevel == 2 || LaserLevel == 4)
        {
            shot.GetComponent<Renderer>().sharedMaterial = purpleLaserMaterial;
        }
    }

    void Update()
    {
        // Shoot a laser when the left mouse button is pressed and the fire rate allows it
        if(Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            if (LaserLevel < 3)
            {
                FireLaser(0f);   
            }
            else
            {
                FireLaser(-0.45f);
                FireLaser(0.45f);
            }
            Sfx.Play(Sound.Laser, 0.55f);
            nextFireTime = Time.time + fireDelay;
        }

        if(Mouse.current.rightButton.wasPressedThisFrame && bombs > 0)
        {
            // Instantiate the bomb prefab at the fire point's position and rotation
            Instantiate(bombPrefab, firePoint.position, firePoint.rotation);
            Sfx.Play(Sound.BombLaunch);
            bombs--;
        }
    }
}
