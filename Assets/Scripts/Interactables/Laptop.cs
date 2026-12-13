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

    //[Header("Audio")]


    int currentCamera;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        for (int i = 0; i < cameraList.Count; i++) {
            cameraList[i].GetComponent<CameraView>().SetCameraName("Cam 0" + (i + 1));
        }
        cameraHUD.SetActive(false);

        panRight.onClick.AddListener(PaneCamRight);
        panLeft.onClick.AddListener(PaneCamLeft);
        currentCamera = 0;
    }

    // Update is called once per frame
    void Update() {
    }

    //------IClickReaction ------//
    public void OnClickReaction() {
        cameraHUD.SetActive(true);
        ChangeCamera();
    }

    public void PaneCamRight() {

    }
    public void PaneCamLeft() {

    }

    void ChangeCamera() {
        cameraList[currentCamera].GetComponent<CameraView>().TurnOnCamera();
        camNumber.text = cameraList[currentCamera].GetComponent<CameraView>().GetCameraName();
        TurnOtherCamerasOff();
    }

    public void ChangeCurrentCamIndex(int index) {
        currentCamera = index;
        ChangeCamera();
    }

    public void TurnOffCamera() {
        cameraList[currentCamera].GetComponent<CameraView>().TurnOffCamera();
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

    //[Obsolete]
    //void HandleCameraChange() {
    //
    //    PlayerDataManager.instance.InvokeCameraChange(currentCamera);
    //
    //}
}
