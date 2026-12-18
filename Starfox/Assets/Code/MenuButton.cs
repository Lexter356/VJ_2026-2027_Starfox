using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    float targetScale = 1.0f;
    public float scaleSpeed = 12.0f;
    
    void OnDisable()
    {
        // Clear the hover effect when the menu closes.
        targetScale = 1.0f;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        // Use unscaled time so the hover animation still runs while paused.
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, Time.unscaledDeltaTime * scaleSpeed);
    }

    // make the button 10% bigger on hover
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        targetScale = 1.1f;
    }

    // shrink back to normal when the mouse leaves
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        targetScale = 1.0f;
    }
}
