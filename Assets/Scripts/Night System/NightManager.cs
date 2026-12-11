using System;
using System.Collections;
using UnityEngine;

/// Runs one night: picks the right NightConfig from the save, runs the
/// 12 AM -> 6 AM clock, and tells the GameManager when the night is won or lost.
/// Put ONE of these in the night scene.
public class NightManager : MonoBehaviour {
    public static NightManager instance;

    public const int EndHour = 6;   // 6 AM

    [Header("Nights")]
    [Tooltip("Night1 - Night5 configs, in order")]
    [SerializeField] NightConfig[] nights;
    [Tooltip("Which night to run if you press Play directly in this scene (no GameManager)")]
    [SerializeField, Range(1, 5)] int testNight = 1;

    [Header("End of Night")]
    [Tooltip("Seconds to show '6 AM' before loading the next night")]
    [SerializeField] float sixAmDelay = 3f;

    [Header("Debug")]
    [Tooltip("Print the night and each new hour to the Console")]
    [SerializeField] bool logHours = true;

    /// The settings for tonight. Other systems read difficulty from here
    public NightConfig Config { get; private set; }
    public int NightNumber => Config != null ? Config.nightNumber : 0;

    /// In-game time from 0 (12 AM) to 6 (6 AM). 1.5 = 1:30 AM
    public float CurrentHour { get; private set; }
    /// Clock-face hour for the HUD: 12, 1, 2, 3, 4, 5, 6
    public int DisplayHour => Mathf.FloorToInt(CurrentHour) == 0 ? 12 : Mathf.FloorToInt(CurrentHour);
    public bool IsRunning { get; private set; }

    /// True once the entity is allowed to start moving tonight
    public bool IsEntityActive => Config != null && CurrentHour >= Config.entityActiveHour;
    /// True during Night 2's customer rush
    public bool IsRushActive => Config != null && Config.hasCustomerRush && CurrentHour >= Config.rushStartHour;
    /// Seconds between customer spawns right now 
    public float CurrentCustomerSpawnInterval =>
        IsRushActive ? Config.customerSpawnInterval / Config.rushSpawnMultiplier : Config.customerSpawnInterval;

    public event Action<NightConfig> OnNightStarted;
    public event Action<int> OnHourChanged;   // passes the whole hour, 0-6
    public event Action OnNightCompleted;
    public event Action OnNightFailed;

    int lastWholeHour;


    #region Setup
    void Awake() {
        if (instance != null && instance != this) {
            Debug.LogWarning("NightManager: a second NightManager was found. Deleting it.");
            Destroy(gameObject);
            return;
        }
        instance = this;

        // Load the config in Awake so other systems can read it in their Start()
        int night = GameManager.instance != null ? GameManager.instance.CurrentNight : testNight;
        Config = GetConfig(night);

        if (Config == null) {
            Debug.LogError($"NightManager: no NightConfig found for night {night}. Check the Nights list.");
            enabled = false;
        }
    }

    void Start() {
        if (Config == null) return;

        CurrentHour = 0f;
        lastWholeHour = 0;
        IsRunning = true;

        if (logHours) Debug.Log($"NightManager: Night {NightNumber} started (AI {Config.entityAiLevel}, power {Config.startingPower}%) - 12 AM");

        OnNightStarted?.Invoke(Config);
        OnHourChanged?.Invoke(0);
    }

    void OnDestroy() {
        if (instance == this) instance = null;
    }
    #endregion


    #region Clock
    void Update() {
        if (!IsRunning) return;

        CurrentHour += Time.deltaTime / Config.realSecondsPerHour;

        int wholeHour = Mathf.Min(Mathf.FloorToInt(CurrentHour), EndHour);
        if (wholeHour != lastWholeHour) {
            lastWholeHour = wholeHour;
            if (logHours) Debug.Log($"NightManager: {DisplayHour} AM");
            OnHourChanged?.Invoke(wholeHour);
        }

        if (CurrentHour >= EndHour) {
            CurrentHour = EndHour;
            WinNight();
        }
    }
    #endregion


    #region Win / Lose
    void WinNight() {
        IsRunning = false;
        if (logHours) Debug.Log($"NightManager: Night {NightNumber} survived!");

        OnNightCompleted?.Invoke();
        StartCoroutine(CompleteAfterDelay());
    }

    IEnumerator CompleteAfterDelay() {
        yield return new WaitForSeconds(sixAmDelay);

        if (GameManager.instance != null) GameManager.instance.CompleteNight();   // saves + loads next night
        else Debug.Log("NightManager: night complete (test mode, no GameManager).");
    }

    /// Call this when the player dies 
    public void LoseNight() {
        if (!IsRunning) return;

        IsRunning = false;
        if (logHours) Debug.Log($"NightManager: Night {NightNumber} failed.");

        OnNightFailed?.Invoke();

        if (GameManager.instance != null) GameManager.instance.FailNight();   // back to menu, progress not saved
        else Debug.Log("NightManager: night failed (test mode, no GameManager).");
    }
    #endregion


    #region Private Helpers
    NightConfig GetConfig(int night) {
        if (nights == null) return null;

        foreach (NightConfig config in nights) {
            if (config != null && config.nightNumber == night) return config;
        }
        return null;
    }
    #endregion


    #region Debug (right-click the component header in Play Mode)
    [ContextMenu("Debug/Skip To 5:59 AM")]
    void DebugSkipToEnd() { CurrentHour = EndHour - 0.02f; }

    [ContextMenu("Debug/Skip One Hour")]
    void DebugSkipHour() { CurrentHour = Mathf.Min(CurrentHour + 1f, EndHour - 0.02f); }

    [ContextMenu("Debug/Lose Night")]
    void DebugLoseNight() { LoseNight(); }
    #endregion
}
