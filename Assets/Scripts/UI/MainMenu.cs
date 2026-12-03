using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// Hooks the main menu buttons up to the GameManager.
public class MainMenu : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] Button newGameButton;
    [SerializeField] Button continueButton;
    [SerializeField] Button optionsButton;
    [SerializeField] Button quitButton;

    [Tooltip("Shows which night Continue loads 'Continue - Night 3'")]
    [SerializeField] TMP_Text continueLabel;
    [Tooltip("The Options panel (built in the Options Menu card)")]
    [SerializeField] GameObject optionsPanel;

    GameManager gameManager;


    #region Setup
    void Start()
    {
        gameManager = GameManager.instance;
        if (gameManager == null)
        {
            Debug.LogError("MainMenu: no GameManager in the scene. Add the GameManager object to MainMenu.");
            return;
        }

        newGameButton.onClick.AddListener(OnNewGame);
        continueButton.onClick.AddListener(OnContinue);
        optionsButton.onClick.AddListener(OnOptions);
        quitButton.onClick.AddListener(OnQuit);

        if (optionsPanel != null) optionsPanel.SetActive(false);
        RefreshContinueButton();
    }
    #endregion


    #region Button Callbacks
    void OnNewGame()
    {
        SetButtonsInteractable(false);   // stop double-clicks while the scene loads
        gameManager.NewGame();
    }

    void OnContinue()
    {
        SetButtonsInteractable(false);
        gameManager.ContinueGame();
    }

    void OnOptions()
    {
        if (optionsPanel == null)
        {
            Debug.Log("MainMenu: Options panel not built yet.");
            return;
        }
        optionsPanel.SetActive(true);
    }

    void OnQuit() { gameManager.QuitGame(); }
    #endregion


    #region Private Helpers
    void RefreshContinueButton()
    {
        // Game beaten so hide Continue entirely
        continueButton.gameObject.SetActive(!gameManager.Data.gameCompleted);

        bool canContinue = gameManager.CanContinue;
        continueButton.interactable = canContinue;

        if (continueLabel != null)
        {
            continueLabel.text = canContinue ? $"Continue - Night {gameManager.NextNight}" : "Continue";
        }
    }

    void SetButtonsInteractable(bool value)
    {
        newGameButton.interactable = value;
        continueButton.interactable = value;
        optionsButton.interactable = value;
        quitButton.interactable = value;
    }
    #endregion
}