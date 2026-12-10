using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Transform rail;
    public Transform player;
    // Chechpoints
    public Transform[] points;
    int lastCheckpoint = 0;
    // Player lives
    public int lives = 3;
    public Health playerHealth;

    public void PlayerDied()
    {
        lives--;
        Debug.Log("Player died! Lives remaining: " + lives);
        if(lives > 0)
        {
            Respawn();
            playerHealth.ResetHealth();
        }
        else
        {
            Debug.Log("Game Over!");
            SceneManager.LoadScene("MainMenu");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(lastCheckpoint < 2 && rail.position.z >= points[lastCheckpoint + 1].position.z)
        {
            lastCheckpoint++;
            Debug.Log("Checkpoint " + lastCheckpoint + " reached!");
        }

        if(Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if(Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            TeleportTo(1);
        }
        else if(Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            TeleportTo(2);
        }
        else if(Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            TeleportTo(3);
        }

        if(Keyboard.current.kKey.wasPressedThisFrame)
        {
            playerHealth.TakeDamage(25);
        }

        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    // Teleports the player and rail to the specified checkpoint index (0 to 2)
    void TeleportTo(int index)
    {
        if(index < 0 || index >= points.Length) return;
        rail.position = new Vector3(0f, 0f, points[index].position.z);
        player.localPosition = Vector3.zero;
        lastCheckpoint = Mathf.Min(index, 2);
    }

    // Respawns the player at the last checkpoint
    void Respawn()
    {
        TeleportTo(lastCheckpoint);
    }
}
