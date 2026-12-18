using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    Image image;

    // Changes the alpha of the image to targetAlpha over duration seconds
    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        // start from the current opacity in case another fade was interrupted
        float startAlpha = image.color.a;
        float t = 0.0f;
        Color color;
        while(t < duration)
        {
            t += Time.deltaTime;
            color = image.color;
            // use elapsed time to blend from the current opacity to the target
            color.a = Mathf.Lerp(startAlpha, targetAlpha, t / duration);
            image.color = color;
            // Wait until the next frame before changing the opacity again.
            yield return null;
        }
        color = image.color;
        // Set the final opacity even for an instant transition (duration = 0).
        color.a = targetAlpha;
        image.color = color;
    }

    void Awake()
    {
        image = GetComponent<Image>();
    }
}
