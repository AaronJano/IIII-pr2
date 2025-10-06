using UnityEngine;

public class Velocidad6 : MonoBehaviour
{
    public float velocidad = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        if (vertical != 0)
        {
            Debug.Log("Vertical result: " + (vertical * velocidad));
        }

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
        {
            Debug.Log("Horizontal result: " + (horizontal * velocidad));
        }
    }
}