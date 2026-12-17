using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// In-night HUD (FNAF style): time + night (top-right), power + usage bars (bottom-left),
/// and a customer order popup (side).
/// Customers:  HUD.instance.ShowOrder("Gas: 23")  /  HUD.instance.HideOrder()

public class HUD : MonoBehaviour {
    public static HUD instance;

    [Header("Night & Time (top-right)")]
    [SerializeField] TMP_Text timeText;
    [SerializeField] TMP_Text nightText;

    [Header("Power (bottom-left)")]
    [SerializeField] TMP_Text powerText;
    [Tooltip("Usage bars from left to right. One bar is always on, plus one per usage level.")]
    [SerializeField] Image[] usageBars;
    [SerializeField] Color lowUsageColor = new Color(0.2f, 0.85f, 0.3f);
    [SerializeField] Color midUsageColor = new Color(0.95f, 0.85f, 0.2f);
    [SerializeField] Color highUsageColor = new Color(0.9f, 0.2f, 0.2f);
    [Tooltip("Optional - found automatically if left empty")]
    [SerializeField] PowerMeter powerMeter;

    [Header("Customer Order (side popup)")]
    [SerializeField] GameObject orderPopup;
    [SerializeField] TMP_Text orderText;


    #region Setup
    void Awake() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void OnEnable() { PowerMeter.OnPowerChanged += UpdatePower; }
    void OnDisable() { PowerMeter.OnPowerChanged -= UpdatePower; }

    void Start() {
        if (powerMeter == null) powerMeter = FindAnyObjectByType<PowerMeter>();
        if (powerMeter != null) UpdatePower(powerMeter.Normalized);

        NightManager night = NightManager.instance;
        if (night != null) {
            night.OnHourChanged += UpdateTime;
            if (nightText != null) nightText.text = $"Night {night.NightNumber}";
            UpdateTime(Mathf.FloorToInt(night.CurrentHour));
        }
        else {
            UpdateTime(0);
            if (nightText != null) nightText.text = "Night -";
        }

        HideOrder();
    }

    void OnDestroy() {
        if (NightManager.instance != null) NightManager.instance.OnHourChanged -= UpdateTime;
        if (instance == this) instance = null;
    }

    void Update() {
        // PowerMeter has no event for usage changes, so check it every frame
        UpdateUsageBars();
    }
    #endregion


    #region Customer Order
    /// Shows the popup with the customer's order
    public void ShowOrder(string order) {
        if (orderPopup != null) orderPopup.SetActive(true);
        if (orderText != null) orderText.text = order;
    }

    public void HideOrder() {
        if (orderPopup != null) orderPopup.SetActive(false);
    }
    #endregion


    #region Private Helpers
    void UpdateTime(int hour) {
        if (timeText == null) return;
        int displayHour = hour == 0 ? 12 : hour;
        timeText.text = $"{displayHour} AM";
    }

    void UpdatePower(float normalized) {
        if (powerText == null) return;
        powerText.text = $"Power left: {Mathf.CeilToInt(normalized * 100f)}%";
    }

    void UpdateUsageBars() {
        if (usageBars == null || usageBars.Length == 0) return;

        int usage = powerMeter != null ? powerMeter.UsageLevel : 0;
        int barsOn = Mathf.Clamp(usage + 1, 1, usageBars.Length);

        for (int i = 0; i < usageBars.Length; i++) {
            if (usageBars[i] == null) continue;

            bool on = i < barsOn;
            usageBars[i].enabled = on;
            if (!on) continue;

            // FNAF style: first bars green, middle yellow, last ones red
            if (i <= 1) usageBars[i].color = lowUsageColor;
            else if (i == 2) usageBars[i].color = midUsageColor;
            else usageBars[i].color = highUsageColor;
        }
    }
    #endregion


    #region Debug (right-click the component header in Play Mode)
    [ContextMenu("Debug/Show Test Order")]
    void DebugShowOrder() { ShowOrder("Gas: 23"); }

    [ContextMenu("Debug/Hide Order")]
    void DebugHideOrder() { HideOrder(); }
    #endregion
}
