using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class Laptop : MonoBehaviour, IClickReaction {

    [SerializeField] List<GameObject> cameraList;

    [Header("CameraUI")]
    [SerializeField] GameObject cameraHUD;
    [SerializeField] Button panRight;
    [SerializeField] Button panLeft;
    [SerializeField] TMP_Text camNumber;

    [Header("CameraRotation")]
    [SerializeField] float panSpeed;
    [SerializeField] float maxAngle = 45f;
    [SerializeField] float additiveAngle = 15f;

    //[Header("Audio")]


    int currentCamera;
    float newAngle;
    List<Transform> cameraOgPos;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        cameraOgPos = new List<Transform>();
        for (int i = 0; i < cameraList.Count; i++) {
            cameraList[i].GetComponent<CameraView>().SetCameraName("Cam 0" + (i + 1));
            cameraOgPos.Add(cameraList[i].GetComponent<Transform>());
        }
        cameraHUD.SetActive(false);

        panRight.onClick.AddListener(PaneCamRight);
        panLeft.onClick.AddListener(PaneCamLeft);
        currentCamera = 0;
    }

    // Update is called once per frame
    void Update() {
        GetCurrentCamera().localRotation = Quaternion.Lerp(GetCurrentCamera().localRotation, Quaternion.Euler(new Vector3(0, newAngle, 0)), panSpeed);
    }

    //------IClickReaction ------//
    public void OnClickReaction() {
        cameraHUD.SetActive(true);
        ChangeCamera();
    }

    public void PaneCamRight() {
        if (newAngle == maxAngle) {
            return;
        }
        newAngle += additiveAngle;
    }

    public void PaneCamLeft() {
        if (newAngle == -maxAngle) {
            return;
        }
        newAngle -= additiveAngle;
    }

    void ChangeCamera() {
        cameraList[currentCamera].GetComponent<CameraView>().TurnOnCamera();
        camNumber.text = cameraList[currentCamera].GetComponent<CameraView>().GetCameraName();
        newAngle = 0;
        TurnOtherCamerasOff();
    }

    public void ChangeCurrentCamIndex(int index) {
        currentCamera = index;
        ChangeCamera();
    }

    public void TurnOffCamera() {
        cameraList[currentCamera].GetComponent<CameraView>().TurnOffCamera();

        //reset to og position 
        GetCurrentCamera().SetLocalPositionAndRotation(cameraOgPos[currentCamera].localPosition, cameraOgPos[currentCamera].localRotation);
    }

    public void ExitCamera() {
        TurnOffCamera();
        cameraHUD.SetActive(false);
    }

    public void TurnOtherCamerasOff() {
        for (int i = 0; i < cameraList.Count; i++) {
            if (i == currentCamera) {
                continue;
            }
            cameraList[i].GetComponent<CameraView>().TurnOffCamera();
        }
    }

    Transform GetCurrentCamera() => cameraList[currentCamera].GetComponent<Transform>();


}
