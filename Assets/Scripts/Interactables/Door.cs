using System;
using UnityEngine;

public class Door : MonoBehaviour, IClickReaction {

    [SerializeField] float cooldown;
    float timer = 0;
    bool isInside = true;


    void Start() {

    }

    void Update() {
        if (timer > 0) {
            timer -= Time.deltaTime;
        }
    }

    [Obsolete]
    public void OnClickReaction() {
        if (timer > 0) return;
        timer = cooldown;

        isInside = !isInside;
        PlayerDataManager.instance.InvokeDoorInteract(isInside);
    }

}
