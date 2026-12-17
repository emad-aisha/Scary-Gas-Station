using System.Linq;
using UnityEngine;

public class CameraView : MonoBehaviour {

    [SerializeField] GameObject CameraLense;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        TurnOffCamera();
    }

    // Update is called once per frame
    void Update() {

    }

    public void TurnOnCamera() => CameraLense.SetActive(true);

    public void TurnOffCamera() => CameraLense.SetActive(false);

    public void SetCameraName(string newCameraName) => CameraLense.name = newCameraName;

    public string GetCameraName() => CameraLense.name;
}
