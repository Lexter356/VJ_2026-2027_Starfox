using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    float targetScale = 1.0f;
    public float scaleSpeed = 12.0f;
    
    void OnDisable()
    {
        // Reset the scale when the button is disabled
        targetScale = 1.0f;
        transform.localScale = Vector3.one;
    }

    // Update is called once per frame
    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, Time.unscaledDeltaTime * scaleSpeed);
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        // Handle pointer enter event
        // Increase the scale of the button when the pointer enters
        targetScale = 1.1f;
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        // Handle pointer exit event
        targetScale = 1.0f;
    }
}
