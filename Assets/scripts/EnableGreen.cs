using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Number
{
    public GameObject numberCanvas;
    public int numberValue;
}

public class EnableGreen : MonoBehaviour
{
    [Header("Input")]
    public int speed = 0;

    [Header("Targets")]
    public List<Number> targets = new List<Number>();

    private int currentSpeed = -1;

    public void SetSpeed(int newSpeed)
    {
        speed = newSpeed;
    }

    void Update()
    {
        if (currentSpeed == speed)
            return;

        currentSpeed = speed;

        foreach (var target in targets)
        {
            if (target == null)
                continue;

            if (target.numberCanvas == null)
            {
                Debug.LogWarning(
                    $"[EnableGreen] numberCanvas is NULL (value = {target.numberValue})",
                    this
                );
                continue;
            }

            target.numberCanvas.SetActive(currentSpeed >= target.numberValue);
        }
    }
}
