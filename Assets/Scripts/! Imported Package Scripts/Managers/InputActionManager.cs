using UnityEngine;
using UnityEngine.InputSystem;

public class InputActionManager : MonoBehaviour {
    [SerializeField] InputActionAsset inputAsset; // the full asset
    [SerializeField] string actionMap; // the specific one we want to use (ie: "Player)

    public static InputActionManager instance;

    // lets other scripts get the action they want from this specified inputAsset
    public InputAction GetAction(string actionToFind) { return inputAsset.FindActionMap(actionMap).FindAction(actionToFind); }


    #region Setup
    // deals with disabling/enabling the inputActionMap for the other scripts to not worry about it.
    void OnEnable() { inputAsset.FindActionMap(actionMap).Enable(); }
    void OnDisable() { inputAsset.FindActionMap(actionMap).Disable(); }

    // sets up the instance and only makes sure there's one
    void Awake() {
        if (instance == null) instance = this;
        else Destroy(this);
    }
    #endregion

}
