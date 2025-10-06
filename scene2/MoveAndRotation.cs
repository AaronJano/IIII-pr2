using UnityEngine;

public class MoveAndRotation : MonoBehaviour
{
    public float movement_velocity = 1f;
    public float rotation_speed = 90f; // degrees per second
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        if (horizontal != 0)
        {
            transform.Rotate(0, horizontal * rotation_speed * Time.deltaTime, 0);
        }
        float vertical = Input.GetAxis("Vertical");
        if (vertical != 0)
        {
            transform.Rotate(vertical * rotation_speed * Time.deltaTime, 0, 0);
        }

        transform.Translate(Vector3.forward * movement_velocity * Time.deltaTime, Space.Self);
    }
}
