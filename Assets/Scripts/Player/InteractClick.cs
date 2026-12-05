using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractClick : MonoBehaviour {

    [SerializeField] Camera CameraObject;

    //Actions
    InputAction ClickAction;
    InputAction MousePos;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        ClickAction = InputActionManager.instance.GetAction("Interact");
        MousePos = InputActionManager.instance.GetAction("Mouse Position");
    }

    // Update is called once per frame
    void Update() {
        ClickedCustomer();
    }

    void ClickedCustomer() {
        //if we click on the screen shot a raycast (Temp for now Since Aisha is making a interact)
        if (ClickAction.WasCompletedThisFrame()) {

            //get mouse position so the ray will be there
            Ray CameraRay = CameraObject.ScreenPointToRay(MousePos.ReadValue<Vector2>());

            RaycastHit RayCastHit;

            //check if the object was clicked
            bool ClickedObject = Physics.Raycast(CameraRay, out RayCastHit);

            IClickReaction TheCustomer;

            //also check if the object has an IClickReaction interface
            if (ClickedObject && RayCastHit.transform.TryGetComponent<IClickReaction>(out TheCustomer)) {

                //Call the interface
                TheCustomer.OnClickReaction();
            }
        }

    }
}
