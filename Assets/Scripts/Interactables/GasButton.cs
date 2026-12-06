using System;
using TMPro;
using UnityEngine;

public class GasButton : MonoBehaviour, IClickReaction {

    [SerializeField] int number;
    TMP_Text textObject;

    void Start() {
        textObject = GetComponentInChildren<TMP_Text>();
        if (textObject == null) Debug.LogWarning("Cant find a text element in child");
        else { textObject.text = number.ToString(); }
    }

    [Obsolete]
    public void OnClickReaction() {
        Debug.Log("clicked button: " + number);
        PlayerDataManager.instance.InvokeGasEvent(number);
    }
}
