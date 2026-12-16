using UnityEngine;
using UnityEngine.InputSystem;

public class RailMover : MonoBehaviour
{
    public float speed = 20.0f;
    public Transform stopPoint;
    public Renderer floorRenderer;

    void Update()
    {
        Vector3 position = transform.position;
        if (position.z >= stopPoint.position.z)
        {
            Material deck = floorRenderer.material;
            Vector2 offset = deck.mainTextureOffset;
            offset.y = (offset.y + speed * Time.deltaTime * deck.mainTextureScale.y) % 1f;
            deck.mainTextureOffset = offset;
            return;
        }

        float currentSpeed = speed;
        if ((Application.isEditor || Debug.isDebugBuild) && Keyboard.current?.leftShiftKey.isPressed == true)
            currentSpeed *= 10f;

        position.z = Mathf.Min(position.z + currentSpeed * Time.deltaTime, stopPoint.position.z);
        transform.position = position;
    }
}
