using System.Collections.Generic;
using UnityEngine;

public class Laptop : MonoBehaviour, IClickReaction {

    [SerializeField] List<GameObject> CameraList;
    [SerializeField] GameObject CameraOption;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        for (int i = 0; i < CameraList.Count; i++) {
            CameraList[i].GetComponent<CameraView>().SetCameraName("Cam 0" + (i + 1));
        }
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
