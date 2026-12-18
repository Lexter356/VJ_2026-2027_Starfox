using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        if (!EventSystem.current) return;
        // prevent double clicks on Play
        EventSystem.current.enabled = false;

        // draw the fade over the menu buttons
        var canvas = new GameObject("PlayTransition").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        // keep the fade across scenes
        DontDestroyOnLoad(canvas.gameObject);

        var image = new GameObject("Fade").AddComponent<Image>();
        image.rectTransform.SetParent(canvas.transform, false);
        // stretch the image to cover the whole screen
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.sizeDelta = Vector2.zero;
        image.color = Color.clear;

        var fade = image.gameObject.AddComponent<ScreenFader>();
        // run the transition on the fader so it survives the scene change
        fade.StartCoroutine(LoadLevel(fade));
    }

    // load in the background and switch scenes at full black
    static IEnumerator LoadLevel(ScreenFader fade)
    {
        var level = SceneManager.LoadSceneAsync("Level");
        level.allowSceneActivation = false;
        yield return fade.FadeTo(1f, 0.4f);
        level.allowSceneActivation = true;
        // wait for the level to open before fading back in
        yield return level;
        yield return fade.FadeTo(0f, 0.4f);
        Destroy(fade.transform.parent.gameObject);
    }

    public void OpenCredits()
    {
        SceneManager.LoadScene("Credits");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // play the radio mix and unlock the mouse for the menu
    void Start()
    {
        Bgm.SetRadioMode(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

}
