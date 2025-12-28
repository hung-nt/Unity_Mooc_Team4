using UnityEngine;

public class PowerChargeIndicator : MonoBehaviour
{
    [Header("Points")]
    public RectTransform neutralPoint;

    public RectTransform powerMid;
    public RectTransform powerMax;

    public RectTransform chargeMid;
    public RectTransform chargeMax;

    [Header("Motion")]
    public float smoothSpeed = 6f;

    public RectTransform indicator;

    private float displayValue;

    private void Awake()
    {
        if (!indicator)
            indicator = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (!RandomValue.Instance) return;

        // EXPECTED RANGE: [-1 .. 1]
        float target = Mathf.Clamp(
            RandomValue.Instance.currentPowerCharge,
            -1f,
            1f
        );

        displayValue = Mathf.Lerp(
            displayValue,
            target,
            Time.deltaTime * smoothSpeed
        );

        UpdateIndicatorPosition(displayValue);
    }

    private void UpdateIndicatorPosition(float value)
    {
        if (Mathf.Abs(value) < 0.005f)
        {
            indicator.anchoredPosition = neutralPoint.anchoredPosition;
            return;
        }

        if (value > 0f)
        {
            MoveOnPowerPath(value);
        }
        else
        {
            MoveOnChargePath(-value);
        }
    }

    // ================= POWER =================
    private void MoveOnPowerPath(float t)
    {
        t = Mathf.Clamp01(t);

        if (t < 0.5f)
        {
            indicator.anchoredPosition = Vector2.Lerp(
                neutralPoint.anchoredPosition,
                powerMid.anchoredPosition,
                t / 0.5f
            );
        }
        else
        {
            indicator.anchoredPosition = Vector2.Lerp(
                powerMid.anchoredPosition,
                powerMax.anchoredPosition,
                (t - 0.5f) / 0.5f
            );
        }
    }

    // ================= CHARGE =================
    private void MoveOnChargePath(float t)
    {
        t = Mathf.Clamp01(t);

        if (t < 0.5f)
        {
            indicator.anchoredPosition = Vector2.Lerp(
                neutralPoint.anchoredPosition,
                chargeMid.anchoredPosition,
                t / 0.5f
            );
        }
        else
        {
            indicator.anchoredPosition = Vector2.Lerp(
                chargeMid.anchoredPosition,
                chargeMax.anchoredPosition,
                (t - 0.5f) / 0.5f
            );
        }
    }
}
