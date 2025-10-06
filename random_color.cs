using UnityEngine;

public class RandomPositionAndColor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    public Vector3 position_color = new Vector3(0, 0, 0);
    public int frameRate = 120;

    public RandomPositionAndColor(int frameRate)
    {
        this.frameRate = frameRate;
    }

    private int frameCounter = 0;

    // Update is called once per frame
    void Update()
    {
        frameCounter++;
        if (frameCounter >= frameRate)
        {
            frameCounter = 0;
            position_color.y = Random.value;
            position_color.z = Random.value;
            position_color.x = Random.value;

            this.GetComponent<Renderer>().material.color = new Color(position_color.y, position_color.x, position_color.z);
        }
    }
}

