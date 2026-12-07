using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Turn))]
public class Movement : MonoBehaviour {

    [SerializeField] GameObject cameraObject;
    [SerializeField] float smoothTime = 0.5f;
    [Header("Y Values")]
    [SerializeField] float yMultiplier = 1;
    [SerializeField] float yCap = 0.5f;

    [Header("X Values")]
    [SerializeField] float xMultiplier = 1;
    [SerializeField] float xCap = 0.5f;

    Vector3 originalPosition;
    InputAction lookAction;

    Vector3 newPosition;
    Vector3 ignore;

    Turn turn;


    void Start() {
        originalPosition = cameraObject.transform.localPosition;
        lookAction = InputActionManager.instance.GetAction("Mouse Position");

        turn = GetComponent<Turn>();
        turn.OnTurn += ResetMovement;
    }

    void Update() {
        UpdateNewPosition();

        cameraObject.transform.localPosition = Vector3.SmoothDamp(cameraObject.transform.localPosition, newPosition, ref ignore, smoothTime);
    }


    void UpdateNewPosition() {
        Vector3 lookValue = lookAction.ReadValue<Vector2>();
        lookValue.z = 0;// this is for you teehee
        lookValue.x = Mathf.Clamp((lookValue.x - (Screen.width / 2)) / Screen.width, -xCap, xCap) * xMultiplier;
        lookValue.y = Mathf.Clamp((lookValue.y - (Screen.height / 2)) / Screen.height, -yCap, yCap) * yMultiplier;

        newPosition = originalPosition + lookValue;
    }

    void ResetMovement() {
        cameraObject.transform.localPosition = originalPosition;
    }
}
