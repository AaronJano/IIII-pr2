using UnityEngine;

public class distance_from_cube_to_cylinder : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject cube = GameObject.FindWithTag("cube_tag");
        GameObject cylinder = GameObject.FindWithTag("Cylinder_tag");
        if (cube != null && cylinder != null)
        {
            float distance = Vector3.Distance(cube.GetComponent<Transform>().position, cylinder.GetComponent<Transform>().position);
            Debug.Log("Distancia entre el cubo y el cilindro: " + distance);
        }
        else
        {
            Debug.Log("No se encontraron el cubo o el cilindro en la escena.");
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
