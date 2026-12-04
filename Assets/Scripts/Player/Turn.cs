using UnityEngine;
using UnityEngine.InputSystem;

public class Turn : MonoBehaviour {

    [SerializeField] float inputCooldown = 0.1f;
    [SerializeField] bool isDebugging = true;

    float internalTimer = 0;
    InputAction moveAction;

    public delegate void OnTurnEvent();
    public event OnTurnEvent OnTurn;

    void Start() {
        moveAction = InputActionManager.instance.GetAction("Move");
        moveAction.performed += Move;

    }

    void OnDestroy() {
        OnTurn = null;
    }

    void Update() {
        if (internalTimer > 0) {
            internalTimer -= Time.deltaTime;
        }
    }

    void Move(InputAction.CallbackContext context) {
        bool isRight = context.ReadValue<Vector2>().x > 0;
        if (context.ReadValue<Vector2>().x == 0 || internalTimer > 0) return;
        // horizontal movement && off cooldown
        if (isDebugging) {
            string input = isRight ? "d" : "a";
            Debug.Log("you pressed " + input);
        }

        internalTimer = inputCooldown;

        if (gameObject != null) {
            gameObject.transform.Rotate(0, 90 * (isRight ? 1 : -1), 0);
            OnTurn?.Invoke();
        }
    }
}
