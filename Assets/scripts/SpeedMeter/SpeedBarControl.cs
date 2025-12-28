using UnityEngine;
using UnityEngine.UI;

public class SpeedBarControl : MonoBehaviour
{   
    public int speed = 0;
    public int minSpeed = 0;
    public int maxSpeed = 260;
    public float fillAtMin = 0.15f;
    public float fillAtMax = 0.847f;
    private int currentSpeed = -1;
    public void SetSpeed(int newSpeed)
    {
        speed = newSpeed;
    }
    private Image image;
    void Awake()
    {
        image = GetComponent<Image>();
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
            image.fillAmount = fillAtMin + (fillAtMax - fillAtMin) * (float)(speed-minSpeed) / (maxSpeed-minSpeed);
        }
    }
}
