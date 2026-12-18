using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;




public class Laptop : MonoBehaviour, IClickReaction {

    //made the index readable
    enum AudioIndex { EnterAudio, ExitAudio }

    [SerializeField] List<GameObject> cameraList;

    PowerMeter powerMeter;
    bool powerUsageActive;

    [Header("Camera UI")]
    [SerializeField] GameObject cameraHUD;
    [SerializeField] Button panRight;
    [SerializeField] Button panLeft;
    [SerializeField] TMP_Text camNumber;

    [Header("Camera Rotation")]
    [SerializeField] float panSpeed;
    [SerializeField] float maxAngle = 45f;
    [SerializeField] float additiveAngle = 15f;

    [Header("Player UI")]
    [SerializeField] GameObject Player;
    [SerializeField] GameObject timeTextDisplay;
    [SerializeField] GameObject nightDisplay;
    [SerializeField] GameObject powerTextDisplay;
    [SerializeField] GameObject powerUsageDisplay;
    [SerializeField] GameObject orderPopUpDisplay;

    [Header("Misc")]
    [SerializeField] GameObject ShopHUD;


    int currentCamera;
    float newAngle;
    List<Vector3> cameraOgPos;

    Vector3 ogTimeTextDisplay;
    Vector3 ogNightDisplay;
    Vector3 ogPowerTextDisplay;
    Vector3 ogPowerUsageDisplay;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        powerMeter = FindAnyObjectByType<PowerMeter>();
        cameraOgPos = new List<Vector3>();

        for (int i = 0; i < cameraList.Count; i++) {
            cameraList[i].GetComponent<CameraView>().SetCameraName("Cam 0" + (i + 1));
            cameraOgPos.Add(cameraList[i].transform.localEulerAngles);
        }

        ogTimeTextDisplay = timeTextDisplay.GetComponent<RectTransform>().anchoredPosition;
        ogNightDisplay = nightDisplay.GetComponent<RectTransform>().anchoredPosition;
        ogPowerTextDisplay = powerTextDisplay.transform.position;
        ogPowerUsageDisplay = powerUsageDisplay.transform.position;

        cameraHUD.SetActive(false);
        ShopHUD.SetActive(false);
        orderPopUpDisplay.SetActive(false);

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
        SetPowerUsage(true);   //for camera power usage
        cameraHUD.SetActive(true);
        ChangeCamera();
        GetComponent<AudioSystem>().PlayAtIndex((int)AudioIndex.EnterAudio);
        AdjustHUDToCameraUI();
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
        SetPowerUsage(false); //for camera power usage
        TurnOffCamera();
        cameraHUD.SetActive(false);
        orderPopUpDisplay.SetActive(true);
        GetComponent<AudioSystem>().PlayAtIndex((int)AudioIndex.ExitAudio);
        ResetUIPositions();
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

    void ResetUIPositions() {
        timeTextDisplay.GetComponent<RectTransform>().anchoredPosition = ogTimeTextDisplay;
        nightDisplay.GetComponent<RectTransform>().anchoredPosition = ogNightDisplay;
        powerTextDisplay.transform.position = ogPowerTextDisplay;
        powerUsageDisplay.transform.position = ogPowerUsageDisplay;
    }

    void AdjustHUDToCameraUI() {
        timeTextDisplay.GetComponent<RectTransform>().anchoredPosition = new Vector3(-95, -158, 0);
        nightDisplay.GetComponent<RectTransform>().anchoredPosition = new Vector3(-95, -233, 0);
        powerTextDisplay.transform.position = new Vector3(99.5f, 134.6f, 0);
        powerUsageDisplay.transform.position = new Vector3(99.5f, 84.6f, 0);
    }

    void SetPowerUsage (bool active) {
        if (powerMeter == null || powerUsageActive == active) {
            return;
        }

        powerUsageActive = active;
        if (active) {
            powerMeter.AddUsage();
        }
        else {
            powerMeter.RemoveUsage();
        }
    }
}
