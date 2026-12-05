using System;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour {
    public static PlayerDataManager instance;

    public delegate void OnGasEventDelegate(int number);
    public event OnGasEventDelegate OnGasEvent;

    /// <summary>
    /// only call this function in GasButton
    /// </summary>
    [Obsolete]
    public void InvokeGasEvent(int number) => OnGasEvent?.Invoke(number);



    void OnDisable() { OnGasEvent = null; }

    // Singleton Setup
    void Start() {
        if (instance == null) instance = this;
        else {
            Debug.LogWarning("Found Duplicate PlayerDataManager. Deleteing self on " + gameObject);
            Destroy(this);
        }
    }

}
