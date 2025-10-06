using UnityEngine;

public class vector3_specs : MonoBehaviour
{
  public Vector3 vector_1 = new Vector3(0f, 0f, 0f);
  public Vector3 vector_2 = new Vector3(0f, 0f, 0f);
  void Start()
  {
    Debug.Log("Magnitud Vector 1: " + vector_1.magnitude);
    Debug.Log("Magnitud Vector 2: " + vector_2.magnitude);
    Debug.Log("Ángulo entre Vector 1 y Vector 2: " + Vector3.Angle(vector_1, vector_2));
    Debug.Log("Distancia entre Vector 1 y Vector 2: " + Vector3.Distance(vector_1, vector_2));
    if (vector_1.y > vector_2.y)
    {
      Debug.Log("Vector 1 está más alto que el Vector 2");
    }
    else if (vector_1.y < vector_2.y)
    {
      Debug.Log("Vector 2 está más alto que el Vector 1");
    }
    else
    {
      Debug.Log("Ambos vectores tienen la misma altura");
    }
  }
  void Update() { }
}
