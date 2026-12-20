using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.InputSystem;



public class Laptop : MonoBehaviour, IClickReaction {

    //made the index readable
    enum AudioIndex { EnterAudio, ExitAudio }

    [SerializeField] List<GameObject> cameraList;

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

    //camera
    int currentCamera;
    float newAngle;

    //positioning
    List<Vector3> cameraOgPos;
    Vector3 ogTimeTextDisplay;
    Vector3 ogNightDisplay;
    Vector3 ogPowerTextDisplay;
    Vector3 ogPowerUsageDisplay;

    //inputActions
    InputAction numPad;
    InputAction moveControls;

    int numPadValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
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
        moveControls = InputActionManager.instance.GetAction("Move");
        numPad = InputActionManager.instance.GetAction("NumPad");
        numPad.performed += GetNumPadNumber;
    }

    // Update is called once per frame
    void Update() {
        //have to set the value because of the scale not adding in time 
        numPadValue = (int)numPad.ReadValue<float>();

        if ((GetRightKeyButtonPress() || panRight.GetComponent<OnButtonHold>().GetisTurning()) && !(newAngle >= maxAngle)) {
            newAngle += additiveAngle;
        }

        if ((GetLeftKeyButtonPress() || panLeft.GetComponent<OnButtonHold>().GetisTurning()) && !(newAngle <= -maxAngle)) {
            newAngle -= additiveAngle;
        }

        GetCurrentCamera().localRotation = Quaternion.Lerp(GetCurrentCamera().localRotation,
         Quaternion.Euler(new Vector3(GetCurrentOgCamera().x, GetCurrentOgCamera().y + newAngle, GetCurrentOgCamera().z)), panSpeed);
    }

    //------IClickReaction ------//
    public void OnClickReaction() {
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

    //for panning on keyboard controls
    bool GetRightKeyButtonPress() {
        if (moveControls.activeControl?.IsPressed() != null && moveControls.ReadValue<Vector2>().x >= 0f) {
            return true;
        }
        else if (moveControls.WasReleasedThisFrame()) {
            //return false
        }
        return false;
    }
    bool GetLeftKeyButtonPress() {
        if (moveControls.activeControl?.IsPressed() != null && moveControls.ReadValue<Vector2>().x <= 0f) {
            return true;
        }
        else if (moveControls.WasReleasedThisFrame()) {
            //return false
        }
        return false;
    }

    void GetNumPadNumber(InputAction.CallbackContext eventData) => ChangeCurrentCamIndex(numPadValue);

}
