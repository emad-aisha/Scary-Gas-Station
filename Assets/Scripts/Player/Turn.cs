using UnityEngine;
using UnityEngine.InputSystem;

public class Turn : MonoBehaviour
{
    InputAction moveAction;

    [SerializeField] float inputCooldown = 0.1f;
    [SerializeField] float smoothTime = 0.5f;
    float internalTimer = 0;
    float newAngle;

    public delegate void OnTurnEvent();
    public event OnTurnEvent OnTurn;

    #region Setup
    void Start()
    {
        moveAction = InputActionManager.instance.GetAction("Move");
        moveAction.performed += Rotate;
        newAngle = 180;
    }

    void OnDestroy() { OnTurn = null; }

    #endregion

    void Update()
    {
        if (internalTimer > 0) { internalTimer -= Time.deltaTime; }

        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(new Vector3(0, newAngle, 0)), smoothTime);
    }

    void Rotate(InputAction.CallbackContext context)
    {
        bool isRight = context.ReadValue<Vector2>().x > 0;
        if (context.ReadValue<Vector2>().x == 0 || internalTimer > 0) return;
        // horizontal movement && off cooldown
        internalTimer = inputCooldown;


        newAngle += 90 * (isRight ? 1 : -1);
        OnTurn?.Invoke();
    }

}
