using UnityEngine;

public class Floodlight : MonoBehaviour {
    [SerializeField] private OnButtonHold holdButton;
    [SerializeField] private Light floodLight;

    private PowerMeter powerMeter;

    private bool isOn;

    public bool IsOn => isOn;

    void Start() 
    {
        floodLight.enabled = false;
        powerMeter = FindAnyObjectByType<PowerMeter>();
    }


    void Update() 
    {
        bool shouldBeOn = holdButton != null && holdButton.GetisTurning();
        if (shouldBeOn == isOn) 
        {
            return;
        }
        isOn = shouldBeOn;
        floodLight.enabled = isOn;
        UpdatePowerUsage();
    }

    void OnDisable() 
    {
        if (isOn && powerMeter != null) 
        {
            powerMeter.RemoveUsage();
        }
        isOn = false;
        floodLight.enabled = false;
    }

    private void UpdatePowerUsage() {
        if (powerMeter == null) 
        {
            return;
        }
        if (isOn) 
        {
            powerMeter.AddUsage();
        }
        else 
        {
            powerMeter.RemoveUsage();
        }
    }
}
