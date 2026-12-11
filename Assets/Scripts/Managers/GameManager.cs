using UnityEngine;
using UnityEngine.SceneManagement;

/// Owns game flow: New Game / Continue, which night is being played,
/// winning/losing a night, and scene loading. Lives in the MainMenu scene
/// and survives scene loads.
public class GameManager : MonoBehaviour {
    public static GameManager instance;

    [Header("Scenes")]
    [SerializeField] string mainMenuScene = "MainMenu";
    [Tooltip("The gameplay scene every night uses. SampleScene until the real one exists.")]
    [SerializeField] string nightScene = "SampleScene";
    [Tooltip("Leave empty until the Win/Credits scene exists - we'll go back to the main menu instead.")]
    [SerializeField] string winScene = "";

    [Header("Game Settings")]
    [SerializeField] int totalNights = 5;
    [SerializeField] int startingMoney = 0;

    public SaveData Data { get; private set; }
    public int CurrentNight { get; private set; } = 1;
    public int TotalNights => totalNights;

    ///True when at least one night is beaten and the game isn't finished.
    public bool CanContinue => Data.lastNightWon > 0 && !Data.gameCompleted;

    ///The night Continue will load.
    public int NextNight => Mathf.Clamp(Data.lastNightWon + 1, 1, totalNights);


    #region Setup
    void Awake() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        Data = SaveSystem.Load();
        GameSettings.ApplyAll();
    }

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
        // Each scene may have its own AudioSystemManager, so re-apply volumes
        GameSettings.ApplyAudioGroups();
    }
    #endregion


    #region Menu Actions
    public void NewGame() {
        Data = new SaveData { money = startingMoney };
        SaveSystem.Save(Data);   // overwrite any old save
        StartNight(1);
    }

    public void ContinueGame() {
        if (!CanContinue) {
            Debug.LogWarning("GameManager: Continue pressed but there's nothing to continue.");
            return;
        }
        StartNight(NextNight);
    }

    public void QuitGame() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    #endregion


    #region Night Flow
    public void StartNight(int night) {
        CurrentNight = Mathf.Clamp(night, 1, totalNights);
        LoadScene(nightScene);
    }

    ///Call when the player survives until 6 AM.
    public void CompleteNight() {
        Data.lastNightWon = Mathf.Max(Data.lastNightWon, CurrentNight);
        if (CurrentNight >= totalNights) Data.gameCompleted = true;
        SaveSystem.Save(Data);

        if (Data.gameCompleted) LoadWinScreen();
        else StartNight(CurrentNight + 1);
    }

    ///Call when the player dies. Throws away anything earned/spent this night.
    public void FailNight() {
        Data = SaveSystem.Load();
        ReturnToMainMenu();
    }

    public void ReturnToMainMenu() { LoadScene(mainMenuScene); }
    #endregion


    #region Private Helpers
    void LoadWinScreen() {
        if (string.IsNullOrEmpty(winScene)) ReturnToMainMenu();
        else LoadScene(winScene);
    }

    void LoadScene(string sceneName) {
        Time.timeScale = 1f;   // in case we left from a paused state
        SceneManager.LoadScene(sceneName);
    }
    #endregion


    #region Debug (right-click the component header in Play Mode)
    [ContextMenu("Debug/Complete Current Night")]
    void DebugCompleteNight() { CompleteNight(); }

    [ContextMenu("Debug/Fail Current Night")]
    void DebugFailNight() { FailNight(); }

    [ContextMenu("Debug/Delete Save")]
    void DebugDeleteSave() {
        SaveSystem.Delete();
        Data = new SaveData();
        Debug.Log("GameManager: save deleted.");
    }
    #endregion
}
