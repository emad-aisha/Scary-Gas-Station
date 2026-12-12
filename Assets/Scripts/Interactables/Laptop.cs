using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Laptop : MonoBehaviour, IClickReaction {

    [SerializeField] List<GameObject> cameraList;

    [Header("CameraUI")]
    [SerializeField] GameObject cameraHUD;
    [SerializeField] Button paneRight;
    [SerializeField] Button paneLeft;
    [SerializeField] List<Button> camButtons;


    int currentCamera = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        for (int i = 0; i < cameraList.Count; i++) {
            cameraList[i].GetComponent<CameraView>().SetCameraName("Cam 0" + (i + 1));
        }

        cameraHUD.SetActive(false);



        paneRight.onClick.AddListener(PaneCamRight);
        paneLeft.onClick.AddListener(PaneCamLeft);
    }

    // Update is called once per frame
    void Update() {

    }

    public void OnClickReaction() {
        Debug.Log("you clicked the laptop");

        if (cameraList.Count >= 0) {
            cameraList[0].GetComponent<CameraView>().TurnOnCamera();
            cameraHUD.SetActive(true);
        }
        else {
            Debug.Log("CameraList is empty");

        }
    }

    void OnSelect(UnityEngine.EventSystems.BaseEventData eventData) {
        //eventData.
    }

    public void PaneCamRight() {

    }
    public void PaneCamLeft() {

    }
}
