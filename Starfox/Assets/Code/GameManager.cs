using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public Transform rail;
    public Transform player;
    // Checkpoints
    public Transform[] points;
    int lastCheckpoint = 0;
    public int lives = 3;
    public Health playerHealth;
    public Transform enemies;
    public PlayerWeapons playerWeapons;
    List<float> enemyStartZ = new List<float>();
    public ScreenFader screenFader;
    public GameObject gameOverText;
    public GameObject playerModel;
    // PlayerController, PlayerAim, PlayerWeapons, BarrelRoll
    public MonoBehaviour[] playerControls;
    public RailMover railMover;
    public Explosion explosionPrefab;
    bool busy = false;

    IEnumerator DeathSequence()
    {
<<<<<<< HEAD
        lives--;
        Debug.Log("Player died! Lives remaining: " + lives);
=======
        busy = true;
        Instantiate(explosionPrefab, player.position, Quaternion.identity).Setup(4f);
        SetPlayerActive(false);
        // Wait for 1 second, fade to black over 0.5 seconds
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(screenFader.FadeTo(1f, 0.5f));
>>>>>>> ebb8d08624f346fa09a4047eb04b1d1d96ef0fe3
        if(lives > 0)
        {
            Respawn();
            SetPlayerActive(true);
            // Fade back in over 0.5 seconds
            yield return StartCoroutine(screenFader.FadeTo(0f, 0.5f));
            busy = false;
        }
        else
        {
<<<<<<< HEAD
            Debug.Log("Game Over!");
=======
            gameOverText.SetActive(true);
            yield return new WaitForSeconds(3f);
>>>>>>> ebb8d08624f346fa09a4047eb04b1d1d96ef0fe3
            SceneManager.LoadScene("MainMenu");
        }
    }

    IEnumerator TeleportSequence(int index)
    {
        busy = true;
        yield return StartCoroutine(screenFader.FadeTo(1f, 0.25f));
        TeleportTo(index);
        yield return StartCoroutine(screenFader.FadeTo(0f, 0.25f));
        busy = false;
    }

    public void PlayerDied()
    {
        StopAllCoroutines();
        lives--;
        StartCoroutine(DeathSequence());
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < enemies.childCount; i++)
        {
            enemyStartZ.Add(enemies.GetChild(i).position.z);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(lastCheckpoint < 2 && rail.position.z >= points[lastCheckpoint + 1].position.z)
        {
            lastCheckpoint++;
            Debug.Log("Checkpoint " + lastCheckpoint + " reached!");
        }

        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("MainMenu");
        }

        if(busy) return;

        if(Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if(Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            StartCoroutine(TeleportSequence(1));
        }
        else if(Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            StartCoroutine(TeleportSequence(2));
        }
        else if(Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            StartCoroutine(TeleportSequence(3));
        }

        if(Keyboard.current.kKey.wasPressedThisFrame)
<<<<<<< HEAD
        {
            playerHealth.TakeDamage(25);
        }

        if(Keyboard.current.escapeKey.wasPressedThisFrame)
=======
>>>>>>> ebb8d08624f346fa09a4047eb04b1d1d96ef0fe3
        {
            playerHealth.TakeDamage(25);
        }
    }

    // Teleports the player and rail to the specified checkpoint index (0 to 3)
    void TeleportTo(int index)
    {
        // Teleport the rail and player to the specified checkpoint index
        if(index < 0 || index >= points.Length) return;
        rail.position = new Vector3(0f, 0f, points[index].position.z);
        player.localPosition = Vector3.zero;
        lastCheckpoint = Mathf.Min(index, 2);

        // Reset enemies that are ahead of the checkpoint
        for(int i = 0; i < enemies.childCount; i++)
        {
            Transform enemy = enemies.GetChild(i);
            if(enemyStartZ[i] > points[index].position.z)
            {
                enemy.gameObject.SetActive(false);
                enemy.gameObject.SetActive(true);
                Health enemyHealth = enemy.GetComponent<Health>();
                if(enemyHealth != null)
                {
                    enemyHealth.ResetHealth();
                }
            }

        }

        // Old shots must not kill freshly revived enemies or generate extra drops.
        ClearTransient<EnemyBullet>();
        ClearTransient<Laser>();
        ClearTransient<Bomb>();
        ClearTransient<Pickup>();
        FindAnyObjectByType<HUD>().ClearPickup();
        player.GetComponent<ShipCollision>().ResetImpact();

        // Reset the player's weapons
        playerWeapons.ResetWeapons();
        playerHealth.ResetHealth();
    }

    static void ClearTransient<T>() where T : MonoBehaviour
    {
        foreach (T item in FindObjectsByType<T>())
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }
    }

    // Respawns the player at the last checkpoint
    void Respawn()
    {
        TeleportTo(lastCheckpoint);
    }

    // Called when the boss is defeated
    public void BossDefeated()
    {
        Debug.Log("Boss defeated!");
        Invoke(nameof(GoToCredits), 3f);
    }

    // Loads the credits scene
    void GoToCredits()
    {
        SceneManager.LoadScene("Credits");
    }

    void SetPlayerActive(bool active)
    {
        foreach (MonoBehaviour control in playerControls)
        {
            control.enabled = active;
        }
        playerModel.SetActive(active);
        railMover.enabled = active;
    }
}
