using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// Makes a menu button's text italic while hovered or selected.
/// The yellow tint is still handled by the Button's Color Tint.
[RequireComponent(typeof(Button))]
public class MenuButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler {
    Button button;
    TMP_Text label;

    void Awake() {
        button = GetComponent<Button>();
        label = GetComponentInChildren<TMP_Text>();
    }

    // Reset when the menu/panel is hidden so text doesn't stay italic
    void OnDisable() { SetItalic(false); }

    public void OnPointerEnter(PointerEventData eventData) { SetItalic(true); }
    public void OnPointerExit(PointerEventData eventData) { SetItalic(false); }
    public void OnSelect(BaseEventData eventData) { SetItalic(true); }
    public void OnDeselect(BaseEventData eventData) { SetItalic(false); }

    void SetItalic(bool italic) {
        if (label == null) return;

        // Greyed-out buttons never go italic
        if (italic && !button.interactable) return;

        // Only flip the Italic flag so other styles (like Small Caps) stay
        if (italic) label.fontStyle |= FontStyles.Italic;
        else label.fontStyle &= ~FontStyles.Italic;
    }
}
