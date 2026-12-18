using UnityEngine;

public class RailMover : MonoBehaviour
{
    public float speed = 20.0f;
    public Transform stopPoint;
    public Renderer floorRenderer;

    // move the rail forward until it reaches the boss
    void Update()
    {
        Vector3 position = transform.position;
        // scroll the floor to simulate movement during the boss fight
        if (position.z >= stopPoint.position.z)
        {
            // scroll this floor without changing other objects that share the material
            Material deck = floorRenderer.material;
            Vector2 offset = deck.mainTextureOffset;
            // wrap the offset after each tile
            offset.y = (offset.y + speed * Time.deltaTime * deck.mainTextureScale.y) % 1f;
            deck.mainTextureOffset = offset;
            return;
        }

        // avoid moving past the end of the rail
        position.z = Mathf.Min(position.z + speed * Time.deltaTime, stopPoint.position.z);
        transform.position = position;
    }
}
