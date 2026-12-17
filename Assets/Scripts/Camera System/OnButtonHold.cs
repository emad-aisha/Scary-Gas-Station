using UnityEngine;
using UnityEngine.EventSystems;

public class OnButtonHold : MonoBehaviour, IPointerDownHandler, IPointerUpHandler {

    bool isTurning = false;

    // int turnAmount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {

    }

    // Update is called once per frame
    void Update() {

    }
    public void OnPointerDown(PointerEventData eventData) => isTurning = true;

    public void OnPointerUp(PointerEventData eventData) => isTurning = false;

    public bool GetisTurning() => isTurning;
}
