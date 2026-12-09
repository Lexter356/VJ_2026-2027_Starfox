using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapons : MonoBehaviour
{
    // The laser prefab to instantiate when firing
    public GameObject laserPrefab;
    public GameObject bombPrefab;
    public int bombs = 3;
    // The point from which the laser will be fired
    public Transform firePoint;
    public float fireDelay = 0.15f;
    float nextFireTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Shoot a laser when the left mouse button is pressed and the fire rate allows it
        if(Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            // Instantiate the laser prefab at the fire point's position and rotation
            Instantiate(laserPrefab, firePoint.position, firePoint.rotation);
            nextFireTime = Time.time + fireDelay;
        }

        if(Mouse.current.rightButton.wasPressedThisFrame && bombs > 0)
        {
            // Instantiate the bomb prefab at the fire point's position and rotation
            Instantiate(bombPrefab, firePoint.position, firePoint.rotation);
            bombs--;
        }
    }
}
