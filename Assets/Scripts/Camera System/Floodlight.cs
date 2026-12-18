using UnityEngine;

public class Floodlight : MonoBehaviour 
{
    [SerializeField] private OnButtonHold holdButton;
    [SerializeField] private Light floodLight;

    private bool isOn;

    public bool IsOn => isOn;

    void Start() 
    {
        floodLight.enabled = false;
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
    }

    void OnDisable() 
    {
        isOn = false;
        floodLight.enabled = false;
    }
}
