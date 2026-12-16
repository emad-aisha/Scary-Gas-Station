using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class Laptop : MonoBehaviour, IClickReaction {

    //made the index readable
    enum AudioIndex { EnterAudio, ExitAudio }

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


    [Header("Misc")]
    [SerializeField] GameObject ShopHUD;
    [SerializeField] GameObject Player;


    int currentCamera;
    float newAngle;
    List<Vector3> cameraOgPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        cameraOgPos = new List<Vector3>();

        for (int i = 0; i < cameraList.Count; i++) {
            cameraList[i].GetComponent<CameraView>().SetCameraName("Cam 0" + (i + 1));
            cameraOgPos.Add(cameraList[i].transform.localEulerAngles);
        }

        cameraHUD.SetActive(false);

        currentCamera = 0;
    }

    // Update is called once per frame
    void Update() {

        if (panRight.GetComponent<OnButtonHold>().GetisTurning() && !(newAngle >= maxAngle)) {
            newAngle += additiveAngle;
        }

        if (panLeft.GetComponent<OnButtonHold>().GetisTurning() && !(newAngle <= -maxAngle)) {
            newAngle -= additiveAngle;
        }

        GetCurrentCamera().localRotation = Quaternion.Lerp(GetCurrentCamera().localRotation,
         Quaternion.Euler(new Vector3(GetCurrentOgCamera().x, GetCurrentOgCamera().y + newAngle, GetCurrentOgCamera().z)), panSpeed);
    }

    //------IClickReaction ------//
    public void OnClickReaction() {
        cameraHUD.SetActive(true);
        ChangeCamera();
        Player.GetComponent<Turn>().enabled = false;
        Player.GetComponent<Movement>().enabled = false;
        GetComponent<AudioSystem>().PlayAtIndex((int)AudioIndex.EnterAudio);
    }

    void ChangeCamera() {
        TurnOtherCamerasOff();

        cameraList[currentCamera].GetComponent<CameraView>().TurnOnCamera();
        camNumber.text = cameraList[currentCamera].GetComponent<CameraView>().GetCameraName();
        newAngle = 0;
    }

    public void ChangeCurrentCamIndex(int index) {
        currentCamera = index;
        cameraList[currentCamera].GetComponent<AudioSystem>().Play();
        ChangeCamera();
    }

    public void TurnOffCamera() {
        cameraList[currentCamera].GetComponent<CameraView>().TurnOffCamera();

        //reset to og position 
        GetCurrentCamera().localEulerAngles.Set(GetCurrentOgCamera().x,
          GetCurrentOgCamera().y, GetCurrentOgCamera().z);
    }

    public void ExitCamera() {
        TurnOffCamera();
        cameraHUD.SetActive(false);
        Player.GetComponent<Turn>().enabled = true;
        Player.GetComponent<Movement>().enabled = true;
        GetComponent<AudioSystem>().PlayAtIndex((int)AudioIndex.ExitAudio);
    }

    public void TurnOtherCamerasOff() {
        for (int i = 0; i < cameraList.Count; i++) {
            if (i == currentCamera) {
                continue;
            }
            cameraList[i].GetComponent<CameraView>().TurnOffCamera();
        }
    }

    Transform GetCurrentCamera() => cameraList[currentCamera].transform;

    Vector3 GetCurrentOgCamera() => cameraOgPos[currentCamera];


}
