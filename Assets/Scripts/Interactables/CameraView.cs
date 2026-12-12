using UnityEngine;

public class CameraView : MonoBehaviour {

    [SerializeField] GameObject CameraLense;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        CameraLense.SetActive(false);
    }

    // Update is called once per frame
    void Update() {

    }

    public void TurnOnCamera() {
        CameraLense.SetActive(true);
    }
}
