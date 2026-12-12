using System.Collections.Generic;
using UnityEngine;

public class Laptop : MonoBehaviour, IClickReaction {

    [SerializeField] List<GameObject> CameraList;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {

    }

    public void OnClickReaction() {
        Debug.Log("you clicked the laptop");

        if (CameraList.Count >= 0) {
            CameraList[0].GetComponent<CameraView>().TurnOnCamera();
        }
        else {
            Debug.Log("CameraList is empty");

        }
    }
}
