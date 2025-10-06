using UnityEngine;

public class MoveToSphere : MonoBehaviour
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
            Vector3 direction = sphere.transform.position - transform.position;
            direction.Normalize();
            transform.Translate(direction * movement_velocity * Time.deltaTime, Space.World);
        }
    }
}
