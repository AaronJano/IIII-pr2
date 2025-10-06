using UnityEngine;

public class ThreePositions : MonoBehaviour
{
    public Vector3 cube_displacement = new Vector3(0f, 0f, 0f);
    public Vector3 sphere_displacement = new Vector3(0f, 0f, 0f);
    public Vector3 cylinder_displacement = new Vector3(0f, 0f, 0f);

    private GameObject cube;
    private GameObject sphere;
    private GameObject cylinder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cube = GameObject.FindWithTag("cube_tag");
        sphere = GameObject.FindWithTag("sphere_tag");
        cylinder = GameObject.FindWithTag("Cylinder_tag");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetAxis("Jump") > 0f)
        {
            if (cube != null)
            {
                cube.transform.position += cube_displacement;
                cube = null;
            }
            else if (sphere != null)
            {
                sphere.transform.position += sphere_displacement;
                sphere = null;
            }
            else if (cylinder != null)
            {
                cylinder.transform.position += cylinder_displacement;
                cylinder = null;
            }
        }
    }
}
