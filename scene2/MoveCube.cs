using UnityEngine;
using UnityEngine.UIElements;

public class MoveCube : MonoBehaviour
{
    public Vector3 moveDirection = new Vector3(0f, 0f, 0f); // Move along the x-axis
    public float speed = 1f; // speed of movement
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(moveDirection.x * speed, moveDirection.y * speed, moveDirection.z * speed, Space.World);
    }
}
