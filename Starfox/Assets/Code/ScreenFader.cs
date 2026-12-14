using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    Image image;

    // Changes the alpha of the image to targetAlpha over duration seconds
    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = image.color.a;
        float t = 0.0f;
        Color color;
        while(t < duration)
        {
            t += Time.deltaTime;
            color = image.color;
            color.a = Mathf.Lerp(startAlpha, targetAlpha, t / duration);
            image.color = color;
            // Pauses until next frame
            yield return null;
        }
        color = image.color;
        color.a = targetAlpha;
        image.color = color;
    }

    void Awake()
    {
        image = GetComponent<Image>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
