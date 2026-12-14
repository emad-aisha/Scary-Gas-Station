using UnityEngine;
using System;
public class PowerMeter : MonoBehaviour {
    public static event Action<float> OnPowerChanged;   // for UI bars and sounds. Fires on every power change
    public static event Action OnPowerDepleted;

    [SerializeField] private float maxPower;
    [SerializeField] private float baseDrainPerSecond;
    [SerializeField] private float drainPerUsageLevel;
    [SerializeField] private float current;
    [SerializeField] private int usageLevel;

    private bool depleted;

    public float Current => current;
    public float Max => maxPower;
    public float Normalized => maxPower > 0f ? current / maxPower : 0f;
    public bool IsEmpty => current <= 0f;
    public int UsageLevel => usageLevel;

    private void Start() 
    {
        if (maxPower <= 0f) 
        {
            Debug.LogWarning("PowerMeter on " + gameObject.name + " needs a Max Power above 0.");
            enabled = false;
            return;
        }

        depleted = false;
        SetPower(StartingPower());
    }

    private void Update() 
    {
        if (IsEmpty) 
        {
            return;
        }

        SetPower(current - CurrentDrain() * Time.deltaTime);
    }

    // Call when something starts using power (laptop opened, floodlight on).
    public void AddUsage() {
        usageLevel++;
    }

    // Call when something stops using power.
    public void RemoveUsage() 
    {
        usageLevel = Mathf.Max(0, usageLevel - 1);
    }

    // call to refill power to full (fuse placed in the power box).
    public void Restore() 
    {
        depleted = false;
        SetPower(maxPower);
    }

    private float CurrentDrain() 
    {
        return baseDrainPerSecond + usageLevel * drainPerUsageLevel;
    }

    private void SetPower(float value) 
    {
        current = Mathf.Clamp(value, 0f, maxPower);
        OnPowerChanged?.Invoke(Normalized);

        if (IsEmpty && !depleted) 
        {
            depleted = true;
            OnPowerDepleted?.Invoke();
        }
    }

    [ContextMenu("Test: Add Usage")]
    private void TestAddUsage() 
    {
        AddUsage();
    }

    [ContextMenu("Test: Remove Usage")]
    private void TestRemoveUsage() 
    {
        RemoveUsage();
    }

    [ContextMenu("Test: Restore")]
    private void TestRestore() 
    {
        Restore();
    }

    private float StartingPower() 
    {
        NightManager night = NightManager.instance;
        if (night == null || night.Config == null) 
        {
            return maxPower;
        }
        return maxPower * night.Config.startingPower / 100f;
    }
}

