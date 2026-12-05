using System;
using UnityEngine;

public class GasButton : MonoBehaviour, IClickReaction {
    [SerializeField] int number;

    [Obsolete]
    public void OnClickReaction() {
        Debug.Log("clicked button: " + number);
        PlayerDataManager.instance.InvokeGasEvent(number);
    }
}
