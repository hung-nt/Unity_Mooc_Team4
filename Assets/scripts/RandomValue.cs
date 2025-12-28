using UnityEngine;
using System.Reflection;
using System.Collections.Generic;
using System.Collections;

public enum RandomValueType
{
    Int,
    String
}

[System.Serializable]
public class TargetConfig
{
    public MonoBehaviour targetScript;
    public string methodName;
    public RandomValueType targetType;
}

public class RandomValue : MonoBehaviour
{
    [Header("Timing")]
    public float interval = 0.2f;

    [Header("Random Range")]
    public int deltaMax = 10;
    public int minValue = 0;
    public int maxValue = 100;

    [Header("Targets")]
    public List<TargetConfig> targets = new List<TargetConfig>();

    private float elapsedTime;
    private int value;

    void Update()
    {
        elapsedTime += Time.deltaTime;
        if (elapsedTime < interval)
            return;

        elapsedTime = 0f;
        GenerateNextValue();
        DispatchValue();
    }

    void GenerateNextValue()
    {
        int delta = Random.Range(-Mathf.Abs(deltaMax), Mathf.Abs(deltaMax));
        value = Mathf.Clamp(value + delta, minValue, maxValue);
    }

    void DispatchValue()
    {
        foreach (TargetConfig target in targets)
        {
            if (!IsValidTarget(target))
                continue;

            object sendValue = GetValueForTarget(target.targetType);
            InvokeMethod(target, sendValue);
        }
    }

    object GetValueForTarget(RandomValueType type)
    {
        return type == RandomValueType.String
            ? value.ToString()
            : (object)value;
    }

    bool IsValidTarget(TargetConfig target)
    {
        return target != null &&
               target.targetScript != null &&
               !string.IsNullOrEmpty(target.methodName);
    }

    void InvokeMethod(TargetConfig target, object param)
    {
        MethodInfo method = target.targetScript
            .GetType()
            .GetMethod(target.methodName);

        if (method == null)
        {
            Debug.LogWarning($"Method not found: {target.methodName}");
            return;
        }

        try
        {
            method.Invoke(target.targetScript, new object[] { param });
        }
        catch
        {
            Debug.LogError(
                $"Invoke failed: {target.methodName} " +
                $"with value type {param.GetType()}"
            );
        }
    }

    public static RandomValue Instance;

    [Header("Power / Charge Signal")]
    [Range(-1f, 1f)]
    public float currentPowerCharge = 0f;

    [Header("Mock Settings")]
    public float updateInterval = 0.2f;
    public float step = 0.2f;   // amount of change per update

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        StartCoroutine(PowerChargeMockRoutine());
    }

    private IEnumerator PowerChargeMockRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(updateInterval);

            // Randomly choose direction: power or charge
            float direction = Random.value > 0.5f ? 1f : -1f;

            // Update value
            currentPowerCharge += direction * step;

            // Clamp to valid range
            currentPowerCharge = Mathf.Clamp(currentPowerCharge, -1f, 1f);
        }
    }
}