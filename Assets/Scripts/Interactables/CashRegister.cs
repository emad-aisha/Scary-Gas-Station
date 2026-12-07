using System;
using UnityEngine;

public class CashRegister : MonoBehaviour, IClickReaction {


    [Obsolete]
    public void OnClickReaction() {
        Debug.Log("Cash Register");

        PlayerDataManager.instance.InvokeCompleteInteraction();
    }
}
