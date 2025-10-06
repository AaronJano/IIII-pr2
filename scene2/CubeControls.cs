using UnityEngine;

public class CubeControls : MonoBehaviour
{

    public float movement_velocity = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");
        if (horizontal != 0)
        {
            transform.Translate(horizontal * movement_velocity * Time.deltaTime, 0, 0);
        }
        if (vertical != 0)
        {
            transform.Translate(0, vertical * movement_velocity * Time.deltaTime, 0);
        }
    }
}
