using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// Hooks the main menu buttons up to the GameManager.
public class MainMenu : MonoBehaviour {
    [Header("Buttons")]
    [SerializeField] Button newGameButton;
    [SerializeField] Button continueButton;
    [SerializeField] Button optionsButton;
    [SerializeField] Button quitButton;

    [Header("New Game Confirmation")]
    [Tooltip("Popup asking 'Are you sure?' - only shown when there's progress to lose")]
    [SerializeField] GameObject confirmPanel;
    [SerializeField] Button confirmYesButton;
    [SerializeField] Button confirmNoButton;

    [Header("Optional")]
    [Tooltip("Shows which night Continue loads, e.g. 'Continue - Night 3'")]
    [SerializeField] TMP_Text continueLabel;
    [Tooltip("The Options panel (built in the Options Menu card)")]
    [SerializeField] GameObject optionsPanel;

    GameManager gameManager;


    #region Setup
    void Start() {
        gameManager = GameManager.instance;
        if (gameManager == null) {
            Debug.LogError("MainMenu: no GameManager in the scene. Add the GameManager object to MainMenu.");
            return;
        }

        newGameButton.onClick.AddListener(OnNewGame);
        continueButton.onClick.AddListener(OnContinue);
        optionsButton.onClick.AddListener(OnOptions);
        quitButton.onClick.AddListener(OnQuit);

        if (confirmYesButton != null) confirmYesButton.onClick.AddListener(OnConfirmYes);
        if (confirmNoButton != null) confirmNoButton.onClick.AddListener(OnConfirmNo);

        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (confirmPanel != null) confirmPanel.SetActive(false);
        RefreshContinueButton();
    }
    #endregion


    #region Button Callbacks
    void OnNewGame() {
        // Only ask if there's progress that would be wiped
        bool hasProgress = gameManager.Data.lastNightWon > 0;

        if (hasProgress && confirmPanel != null) {
            confirmPanel.SetActive(true);
            return;
        }

        StartNewGame();
    }

    void OnContinue() {
        SetButtonsInteractable(false);
        gameManager.ContinueGame();
    }

    void OnOptions() {
        if (optionsPanel == null) {
            Debug.Log("MainMenu: Options panel not built yet.");
            return;
        }
        optionsPanel.SetActive(true);
    }

    void OnQuit() { gameManager.QuitGame(); }

    void OnConfirmYes() {
        confirmPanel.SetActive(false);
        StartNewGame();
    }

    void OnConfirmNo() { confirmPanel.SetActive(false); }
    #endregion


    #region Private Helpers
    void StartNewGame() {
        SetButtonsInteractable(false);   // stop double-clicks while the scene loads
        gameManager.NewGame();
    }

    void RefreshContinueButton() {
        // Game beaten > hide Continue entirely 
        continueButton.gameObject.SetActive(!gameManager.Data.gameCompleted);

        bool canContinue = gameManager.CanContinue;
        continueButton.interactable = canContinue;

        if (continueLabel != null) {
            continueLabel.text = canContinue ? $"Continue - Night {gameManager.NextNight}" : "Continue";
        }
    }

    void SetButtonsInteractable(bool value) {
        newGameButton.interactable = value;
        continueButton.interactable = value;
        optionsButton.interactable = value;
        quitButton.interactable = value;
    }
    #endregion
}
