using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour {
    public static PlayerDataManager instance;

    public delegate void OnGasDelegate(int number);
    public delegate void OnCompleteInteractionDelegate(List<SnackOptions> snacks);

    #region Gas Event
    public event OnGasDelegate OnGasEvent;
    [Obsolete]
    public void InvokeGasEvent(int number) => OnGasEvent?.Invoke(number);

    #endregion

    #region Complete Event
    public event OnCompleteInteractionDelegate OnCompleteInteraction;
    [Obsolete]
    public void InvokeCompleteInteraction() {
        OnCompleteInteraction?.Invoke(storedSnacks);
        storedSnacks.Clear();
    }

    public enum SnackOptions {
        Option1,
        Option2,
        Option3,
        Option4
    }
    List<SnackOptions> storedSnacks;

    public void AddToShoppingCart(SnackOptions snack) {
        if (storedSnacks == null) storedSnacks = new List<SnackOptions>();
        storedSnacks.Add(snack);
    }

    #endregion



    void OnDisable() {
        OnGasEvent = null;
        OnCompleteInteraction = null;
    }

    // Singleton Setup
    void Start() {
        if (instance == null) instance = this;
        else {
            Debug.LogWarning("Found Duplicate PlayerDataManager. Deleteing self on " + gameObject);
            Destroy(this);
        }
    }

}
