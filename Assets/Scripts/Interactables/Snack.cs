using UnityEngine;
using UnityEngine.InputSystem;

public class Snack : MonoBehaviour {
    Vector3 originalPosition;

    [SerializeField] PlayerDataManager.SnackOptions snackOption;
    [SerializeField] float checkRadius = 1;
    [SerializeField] float smoothTime = 0.3f;
    Vector3 newPosition;

    InputAction mouseAction;

    void Start() {
        originalPosition = newPosition = transform.position;
        mouseAction = InputActionManager.instance.GetAction("Mouse Position");
    }

    void Update() {
        transform.position = Vector3.Lerp(transform.position, newPosition, smoothTime);
    }


    void OnMouseUp() {
        Collider[] overlappingObjects = Physics.OverlapSphere(transform.position, checkRadius);

        foreach (Collider overlappingObject in overlappingObjects) {
            if (overlappingObject.TryGetComponent(out ShoppingCart shoppingCart)) {
                Debug.Log("in shopping cart");
                PlayerDataManager.instance.AddToShoppingCart(snackOption);

                Destroy(gameObject);
                return;
            }
        }

        transform.position = newPosition = originalPosition;
    }

    void OnMouseDrag() {
        Physics.Raycast(Camera.main.ScreenPointToRay(mouseAction.ReadValue<Vector2>()), out RaycastHit hit);
        newPosition = new Vector3(transform.position.x, hit.point.y, hit.point.z);
    }


}
