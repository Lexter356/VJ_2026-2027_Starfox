using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class GameManager : MonoBehaviour
{
    enum GameState {Playing, Dying, Won};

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
    public ParticleSystem checkpointBurstPrefab;
    public HUD hud;
    GameState state = GameState.Playing;
    public GameObject pausePanel;
    [SerializeField] AudioSource bgm;
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioClip[] soundEffects;
    bool paused = false;
    Health[] enemyHealths;

    void Awake() => Sfx.Init(sfx, soundEffects);

    IEnumerator DeathSequence()
    {
        busy = true;
        Instantiate(explosionPrefab, player.position, Quaternion.identity).Setup(4f, Sound.BombExplosion);
        SetPlayerActive(false);
        // Wait for 1 second, fade to black over 0.5 seconds
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(screenFader.FadeTo(1f, 0.5f));
        if(lives > 0)
        {
            Respawn();
            SetPlayerActive(true);
            state = GameState.Playing;
            // Fade back in over 0.5 seconds
            yield return StartCoroutine(screenFader.FadeTo(0f, 0.5f));
            busy = false;
        }
        else
        {
            Debug.Log("Game Over!");
            gameOverText.SetActive(true);
            bgm.Stop();
            Sfx.Play(Sound.GameOver);
            yield return new WaitForSeconds(3f);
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

    IEnumerator VictorySequence()
    {
        busy = true;
        yield return new WaitForSeconds(2f);
        yield return StartCoroutine(screenFader.FadeTo(1f, 1f));
        SceneManager.LoadScene("Credits");
    }

    void SetControlsEnabled(bool enabled)
    {
        foreach (MonoBehaviour control in playerControls)
        {
            control.enabled = enabled;
        }
    }

    public void PlayerDied()
    {
        if(state != GameState.Playing) return;
        state = GameState.Dying;
        StopAllCoroutines();
        lives--;
        Debug.Log("Player died! Lives remaining: " + lives);
        StartCoroutine(DeathSequence());
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyHealths = enemies.GetComponentsInChildren<Health>(true);
        for(int i = 0; i < enemyHealths.Length; i++)
        {
            enemyStartZ.Add(enemyHealths[i].transform.position.z);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(lastCheckpoint < 2 && rail.position.z >= points[lastCheckpoint + 1].position.z)
        {
            lastCheckpoint++;
            Instantiate(checkpointBurstPrefab, player.position, Quaternion.identity, player);
            hud.ShowPickup("CHECKPOINT", Color.green);
            Sfx.Play(Sound.Checkpoint);
            Debug.Log("Checkpoint " + lastCheckpoint + " reached!");
        }

        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(state == GameState.Won) return;
            else if(paused) Resume();
            else Pause();
        }

        if(paused) return;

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
        {
            playerHealth.TakeDamage(25);
        }
    }

    // Teleports the player and rail to the specified checkpoint index (0 to 3)
    void TeleportTo(int index)
    {
        // Teleport the rail and player to the specified checkpoint index
        if(index < 0 || index >= points.Length) return;
        sfx.Stop();
        rail.position = new Vector3(0f, 0f, points[index].position.z);
        player.localPosition = Vector3.zero;
        lastCheckpoint = Mathf.Min(index, 2);

        // Reset enemies that are ahead of the checkpoint
        for(int i = 0; i < enemyHealths.Length; i++)
        {
            if(enemyStartZ[i] > points[index].position.z)
            {
                enemyHealths[i].gameObject.SetActive(false);
                enemyHealths[i].gameObject.SetActive(true);
                enemyHealths[i].ResetHealth();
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
        if(state != GameState.Playing) return;
        state = GameState.Won;
        Debug.Log("Boss defeated!");
        StartCoroutine(VictorySequence());
    }

    void SetPlayerActive(bool active)
    {
        SetControlsEnabled(active);
        playerModel.SetActive(active);
        railMover.enabled = active;
    }

    // Pauses the game and shows the pause menu
    void Pause()
    {
        paused = true;
        bgm.Pause();
        sfx.Pause();
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        SetControlsEnabled(false);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Resumes the game and hides the pause menu
    public void Resume()
    {
        paused = false;
        bgm.UnPause();
        sfx.UnPause();
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        if(state == GameState.Playing) SetControlsEnabled(true);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    // Quits to the main menu from the pause menu
    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
