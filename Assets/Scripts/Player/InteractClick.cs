using UnityEngine;
using UnityEngine.InputSystem;

public class InteractClick : MonoBehaviour {

    // Actions
    InputAction clickAction;
    InputAction mousePos;

    void Start() {
        clickAction = InputActionManager.instance.GetAction("Interact");
        mousePos = InputActionManager.instance.GetAction("Mouse Position");

        clickAction.performed += ClickedCustomer;
    }


    void ClickedCustomer(InputAction.CallbackContext context) {
        // get mouse position so the ray will be there
        Ray cameraRay = Camera.main.ScreenPointToRay(mousePos.ReadValue<Vector2>());
        // Debug.DrawRay(cameraRay.origin, cameraRay.direction, Color.red, 2);

        // check if the object was clicked
        bool hasClickedObject = Physics.Raycast(cameraRay, out RaycastHit hit);

        // also check if the object has an IClickReaction interface
        if (hasClickedObject && hit.transform.TryGetComponent(out IClickReaction clickedObject)) {

            // Call the interface
            clickedObject.OnClickReaction();
        }

    }
}
