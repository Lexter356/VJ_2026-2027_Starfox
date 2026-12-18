using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;

public class GameManager : MonoBehaviour
{
    enum GameState {Playing, Dying, Won}

    public Transform rail;
    public Transform player;
    // Checkpoints
    public Transform[] points;
    int lastCheckpoint;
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
    // block pause and checkpoint shortcuts during transitions
    bool busy;
    static bool restarting;
    const float TeleportFadeTime = 0.25f;
    public ParticleSystem checkpointBurstPrefab;
    public HUD hud;
    GameState state = GameState.Playing;
    public GameObject pausePanel;
    [SerializeField] AudioSource sfx;
    [SerializeField] AudioClip[] soundEffects;
    bool paused;
    Health[] enemyHealths;

    void Awake()
    {
        Sfx.Init(sfx, soundEffects);
        Bgm.SetRadioMode(false);
    }

    IEnumerator DeathSequence()
    {
        busy = true;
        Instantiate(explosionPrefab, player.position, Quaternion.identity).Setup(4f, Sound.BombExplosion);
        SetPlayerActive(false);
        // Let the death explosion play before fading to black.
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(screenFader.FadeTo(1f, 0.5f));
        if(lives > 0)
        {
            // Respawn at the last checkpoint while the screen is black.
            TeleportTo(lastCheckpoint);
            SetPlayerActive(true);
            state = GameState.Playing;
            // Fade back in once the player is active again.
            yield return StartCoroutine(screenFader.FadeTo(0f, 0.5f));
            busy = false;
        }
        else
        {
            Debug.Log("Game Over!");
            gameOverText.SetActive(true);
            Bgm.SetRadioMode(true);
            Sfx.Play(Sound.GameOver);
            yield return new WaitForSeconds(3f);
            SceneManager.LoadScene("MainMenu");
        }
    }

    // hide the jump between checkpoints with a short fade
    IEnumerator TeleportSequence(int index)
    {
        busy = true;
        yield return StartCoroutine(screenFader.FadeTo(1f, TeleportFadeTime));
        if (index == 0)
        {
            // Key 0 reloads the scene. The new GameManager finishes the fade.
            restarting = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            yield break;
        }

        TeleportTo(index);
        yield return StartCoroutine(screenFader.FadeTo(0f, TeleportFadeTime));
        busy = false;
    }

    // start the new scene with a black screen and fade back in
    IEnumerator FadeInAfterRestart()
    {
        busy = true;
        yield return StartCoroutine(screenFader.FadeTo(1f, 0f));
        yield return StartCoroutine(screenFader.FadeTo(0f, TeleportFadeTime));
        busy = false;
    }

    // leave time for the boss explosion before the credits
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

    // only count one lost life per death
    public void PlayerDied()
    {
        if(state != GameState.Playing) return;
        state = GameState.Dying;
        StopAllCoroutines();
        lives--;
        Debug.Log("Player died! Lives remaining: " + lives);
        StartCoroutine(DeathSequence());
    }

    void Start()
    {
        // Cache starting positions, including inactive enemies, for checkpoint resets.
        enemyHealths = enemies.GetComponentsInChildren<Health>(true);
        for(int i = 0; i < enemyHealths.Length; i++)
        {
            enemyStartZ.Add(enemyHealths[i].transform.position.z);
        }

        if (restarting)
        {
            restarting = false;
            StartCoroutine(FadeInAfterRestart());
        }
    }

    void Update()
    {
        // save the next checkpoint as soon as the rail reaches it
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
            if(paused) Resume();
            else if(!busy) Pause();
        }

        if (paused || busy) return;

        if(Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            StartCoroutine(TeleportSequence(0));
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
    }

    // Teleports the player and rail to the specified checkpoint index (0 to 3)
    void TeleportTo(int index)
    {
        if(index < 0 || index >= points.Length) return;
        sfx.Stop();
        // Move the rail to the checkpoint and centre the player on it.
        rail.position = new Vector3(0f, 0f, points[index].position.z);
        player.localPosition = Vector3.zero;
        // jumping to the boss still leaves checkpoint 2 as the respawn point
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
        hud.ClearPickup();
        player.GetComponent<ShipCollision>().ResetImpact();

        // Reset the player's weapons
        playerWeapons.ResetWeapons();
        playerHealth.ResetHealth();
    }

    static void ClearTransient<T>() where T : MonoBehaviour
    {
        foreach (T item in FindObjectsByType<T>())
        {
            // disable collisions immediately because Destroy runs later
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }
    }

    // Called when the boss is defeated
    public void BossDefeated()
    {
        if(state != GameState.Playing) return;
        state = GameState.Won;
        Debug.Log("Boss defeated!");
        StopAllCoroutines();
        StartCoroutine(VictorySequence());
    }

    // stop the rail and hide the ship while the player is dead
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
        Bgm.SetRadioMode(true);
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
        Bgm.SetRadioMode(false);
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
