using UnityEngine;
using UnityEngine.InputSystem;

public abstract class DraggableItem : MonoBehaviour {

    enum Axis {
        x, y, z
    }

    [Header("Generic Dragging Variables")]
    [SerializeField] float checkRadius = 1;
    [SerializeField] float smoothTime = 0.3f;
    [SerializeField] Axis axisToIgnore = Axis.x;
    [Header("")]

    protected string prefferedClass;

    Vector3 originalPosition;
    Vector3 newPosition;
    InputAction mouseAction;


    protected virtual void Start() {
        originalPosition = newPosition = transform.position;
        mouseAction = InputActionManager.instance.GetAction("Mouse Position");
    }

    void Update() { transform.position = Vector3.Lerp(transform.position, newPosition, smoothTime); }



    virtual protected void OnOverlappingGoodObject() {
        Debug.Log("overlapped object");
    }


    void OnMouseUp() {
        Collider[] overlappingObjects = Physics.OverlapSphere(transform.position, checkRadius);

        foreach (Collider overlappingObject in overlappingObjects) {

            if (overlappingObject.TryGetComponent(out DropperItem wantedType) && wantedType.isGoodItem(this)) {
                OnOverlappingGoodObject();
                Destroy(gameObject);
                return;
            }
        }

        transform.position = newPosition = originalPosition;
    }

    void OnMouseDrag() {
        Physics.Raycast(Camera.main.ScreenPointToRay(mouseAction.ReadValue<Vector2>()), out RaycastHit hit);

        Vector3 finalNewPosition = axisToIgnore switch {
            Axis.x => new Vector3(transform.position.x, hit.point.y, hit.point.z),
            Axis.y => new Vector3(hit.point.x, transform.position.y, hit.point.z),
            Axis.z => new Vector3(hit.point.x, hit.point.y, transform.position.z),
            _ => Vector3.zero
        };


        if (finalNewPosition == Vector3.zero) { Debug.LogWarning("AxisToIgnore is not X, Y, or Z. Please fix"); }

        newPosition = finalNewPosition;
    }


}
