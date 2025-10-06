using UnityEngine;

public class MoveToSphereUsingZ : MonoBehaviour
{
    public float movement_velocity = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        GameObject sphere = GameObject.Find("Sphere");
        if (sphere != null)
        {
            transform.LookAt(sphere.transform.position);
            transform.Translate(0, 0, movement_velocity * Time.deltaTime, Space.Self);
        }
    }
}
