using UnityEngine;
using UnityEngine.UI;

public class ComfortGaugeView : MonoBehaviour
{
    [Header("References")]
    public Image speed_power;   // power fill
    public Image charge;        // charge fill

    [Header("Animation")]
    public float smoothSpeed = 5f;

    private float displayValue = 0f;

    private void Update()
    {
        if (!RandomValue.Instance) return;

        float targetValue = Mathf.Clamp(
            RandomValue.Instance.currentPowerCharge,
            -1f,
            1f
        );

        // Smooth value
        displayValue = Mathf.Lerp(
            displayValue,
            targetValue,
            Time.deltaTime * smoothSpeed
        );

        UpdateGauge(displayValue);
    }

    private void UpdateGauge(float value)
    {
        if (!speed_power || !charge) return;

        // Dead zone around neutral
        if (Mathf.Abs(value) < 0.005f)
        {
            speed_power.fillAmount = 0f;
            charge.fillAmount = 0f;
            return;
        }

        if (value > 0f)
        {
            speed_power.fillAmount = Mathf.Clamp01(value);
            charge.fillAmount = 0f;
        }
        else
        {
            charge.fillAmount = Mathf.Clamp01(Mathf.Abs(value));
            speed_power.fillAmount = 0f;
        }
    }
}
