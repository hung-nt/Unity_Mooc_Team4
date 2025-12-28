using UnityEngine;

public class RotationSpeedNeedle : MonoBehaviour
{
    public int speed = 0;
    public int minValue = 0;
    public int maxValue = 100;
    public float angleAtMin = 0;
    public float angleAtMax = 180f;

    private int currentSpeed = -1;
    public void SetSpeed(int newSpeed)
    {
        speed = newSpeed;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (currentSpeed != speed)
        {
            currentSpeed = speed;
            float angle = angleAtMin + (angleAtMax - angleAtMin) * ((float)(speed-minValue) / (maxValue-minValue));
            transform.localEulerAngles = new Vector3(0, 0, angle);
        }
    }
}
