using UnityEngine;
using UnityEngine.InputSystem;

public class BarrelRoll : MonoBehaviour
{
    public Transform roll;
    public float duration = 0.4f;
    public float cooldown = 0.6f;
    // let Health check if the ship is rolling
    public bool isRolling;

    float angle;
    float nextRollTime;

    void Update()
    {
        // check if we can start a barrel roll
        if (!isRolling && Time.time >= nextRollTime && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isRolling = true;
            angle = 0f;
            Sfx.Play(Sound.BarrelRoll);
        }

        // barrel roll animation
        if (isRolling)
        {
            // spread one full turn over the roll duration
            angle += 360f / duration * Time.deltaTime;

            // finish the barrel roll 
            if (angle >= 360f)
            {
                isRolling = false;
                roll.localRotation = Quaternion.identity; // reset rotation
                nextRollTime = Time.time + cooldown; // cooldown
            }
            else
            {
                // rotate the child so the ship can still tilt while rolling
                roll.localRotation = Quaternion.Euler(0, 0, angle);
            }
        }
    }
}
