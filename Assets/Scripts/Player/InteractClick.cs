using UnityEngine;
using UnityEngine.InputSystem;

public class InteractClick : MonoBehaviour {

    // Actions
    InputAction ClickAction;
    InputAction MousePos;

    void Start() {
        ClickAction = InputActionManager.instance.GetAction("Interact");
        MousePos = InputActionManager.instance.GetAction("Mouse Position");

        ClickAction.performed += ClickedCustomer;
    }


    void ClickedCustomer(InputAction.CallbackContext context) {

        // get mouse position so the ray will be there
        Ray CameraRay = Camera.main.ScreenPointToRay(MousePos.ReadValue<Vector2>());

        // check if the object was clicked
        bool HasClickedObject = Physics.Raycast(CameraRay, out RaycastHit hit);

        // also check if the object has an IClickReaction interface
        if (HasClickedObject && hit.transform.TryGetComponent(out IClickReaction ClickedObject)) {

            // Call the interface
            ClickedObject.OnClickReaction();
        }

    }
}
