using UnityEngine;

public class RailMover : MonoBehaviour
{
    public float speed = 20.0f;
    public Transform stopPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Move the rail by speed * Time.deltaTime on the z axis only until it reaches the stop point
        // Time.deltaTime is the seconds since last frame
        // Vector3.forward is (0, 0, 1)
        if(transform.position.z < stopPoint.position.z)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }
}
