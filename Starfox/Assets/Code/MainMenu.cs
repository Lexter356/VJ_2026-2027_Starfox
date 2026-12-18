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
        EventSystem.current.enabled = false;

        var canvas = new GameObject("PlayTransition").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        DontDestroyOnLoad(canvas.gameObject);

        var image = new GameObject("Fade").AddComponent<Image>();
        image.rectTransform.SetParent(canvas.transform, false);
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.sizeDelta = Vector2.zero;
        image.color = Color.clear;

        var fade = image.gameObject.AddComponent<ScreenFader>();
        fade.StartCoroutine(LoadLevel(fade));
    }

    static IEnumerator LoadLevel(ScreenFader fade)
    {
        var level = SceneManager.LoadSceneAsync("Level");
        level.allowSceneActivation = false;
        yield return fade.FadeTo(1f, 0.4f);
        level.allowSceneActivation = true;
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

    void Start()
    {
        Bgm.SetRadio(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

}
