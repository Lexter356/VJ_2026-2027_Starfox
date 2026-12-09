using UnityEngine;
using UnityEngine.InputSystem;

public class BarrelRoll : MonoBehaviour
{
    public Transform roll;
    public float duration = 0.4f;
    public float cooldown = 0.6f;
    public bool isRolling = false;
    float angle = 0.0f;
    int direction = 1;
    float nextRollTime = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Check for barrel roll input and initiate the roll if possible
        if(Keyboard.current.qKey.wasPressedThisFrame && Time.time >= nextRollTime && !isRolling)
        {
            direction = 1;
            isRolling = true;
            angle = 0.0f;
        }
        else if(Keyboard.current.eKey.wasPressedThisFrame && Time.time >= nextRollTime && !isRolling)
        {
            direction = -1;
            isRolling = true;
            angle = 0.0f;
        }

        // If the player is currently rolling, update the roll angle and apply the rotation
        if(isRolling)
        {
            angle += 360.0f / duration * Time.deltaTime;
            roll.localRotation = Quaternion.Euler(0, 0, angle * direction);
            if(angle >= 360.0f)
            {
                isRolling = false;
                roll.localRotation = Quaternion.identity;
                nextRollTime = Time.time + cooldown;
            }
        }
    }
}
