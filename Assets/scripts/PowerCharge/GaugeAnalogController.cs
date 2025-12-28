using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class GaugeAnalogController : MonoBehaviour
{
    public enum GaugeMode
    {
        Manual,
        Auto
    }

    // ================= NEEDLE =================
    [Header("Needle")]
    public Transform needle;

    // ================= ANGLES =================
    [Header("Angles")]
    public float powerStartAngle = 93f;
    public float powerEndAngle = -87f;

    public float chargeStartAngle = 95f;
    public float chargeEndAngle = 155f;

    // ================= STEPS =================
    [Header("Gauge Steps")]
    public int powerAngleSteps = 180;
    public int chargeAngleSteps = 60;

    // ================= MANUAL =================
    [Header("Manual Values")]
    [Range(0f, 180f)] public float powerValue = 0f;
    [Range(-60f, 0f)] public float chargeValue = 0f;

    // ================= MODE =================
    [Header("Mode")]
    public GaugeMode mode = GaugeMode.Auto;

    // ================= RANDOM =================
    [Header("Random")]
    public float randomInterval = 0.6f;

    // ================= FILL =================
    [Header("Fill Images")]
    public List<Image> powerFills = new();
    public List<Image> chargeFills = new();

    // ================= SMOOTH =================
    [Header("Smooth")]
    public float smoothSpeed = 6f;

    // ================= POWER FILL CONFIG =================
    const float POWER_FILL_MIN = 0.29f;
    const float POWER_FILL_MAX = 0.9f;

    // ================= PRIVATE =================
    float targetValue;
    float currentValue;
    float currentNeedleAngle;
    Coroutine randomRoutine;

    void Start()
    {
        ResetFills();
    }

    void Update()
    {
        HandleMode();
        SmoothValue();
        UpdateNeedle();
        UpdateFill();
    }

    void HandleMode()
    {
        if (mode == GaugeMode.Manual)
        {
            StopRandom();
            targetValue = powerValue != 0 ? powerValue : chargeValue;
        }
        else
        {
            StartRandom(-chargeAngleSteps, powerAngleSteps);
        }
    }

    void StartRandom(float min, float max)
    {
        if (randomRoutine == null)
            randomRoutine = StartCoroutine(RandomRoutine(min, max));
    }

    void StopRandom()
    {
        if (randomRoutine != null)
        {
            StopCoroutine(randomRoutine);
            randomRoutine = null;
        }
    }

    IEnumerator RandomRoutine(float min, float max)
    {
        while (true)
        {
            targetValue = Random.Range(min, max);
            yield return new WaitForSeconds(randomInterval);
        }
    }

    void SmoothValue()
    {
        currentValue = Mathf.Lerp(currentValue, targetValue, Time.deltaTime * smoothSpeed);

        if (currentValue > 0)
            currentValue = Mathf.Clamp(currentValue, 0f, powerAngleSteps);
        else
            currentValue = Mathf.Clamp(currentValue, -chargeAngleSteps, 0f);
    }

    void UpdateNeedle()
    {
        if (!needle) return;

        if (currentValue > 0)
            currentNeedleAngle = Mathf.Lerp(powerStartAngle, powerEndAngle, currentValue / powerAngleSteps);
        else if (currentValue < 0)
            currentNeedleAngle = Mathf.Lerp(chargeStartAngle, chargeEndAngle, Mathf.Abs(currentValue) / chargeAngleSteps);
        else
            currentNeedleAngle = powerStartAngle;

        needle.localEulerAngles = new Vector3(0, 0, currentNeedleAngle);
    }

    void UpdateFill()
    {
        ResetFills();

        if (currentValue > 0)
        {
            float percent = currentValue / powerAngleSteps;
            float fill = Mathf.Lerp(POWER_FILL_MIN, POWER_FILL_MAX, percent);
            SetFill(powerFills, fill);
        }
        else if (currentValue < 0)
        {
            float percent = Mathf.Abs(currentValue) / chargeAngleSteps;
            SetFill(chargeFills, percent);
        }
    }

    void SetFill(List<Image> fills, float value)
    {
        value = Mathf.Clamp01(value);
        foreach (var img in fills)
            if (img) img.fillAmount = value;
    }

    void ResetFills()
    {
        foreach (var img in powerFills)
            if (img) img.fillAmount = 0f;

        foreach (var img in chargeFills)
            if (img) img.fillAmount = 0f;
    }
}
