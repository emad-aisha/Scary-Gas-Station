using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// Options panel: volume sliders, quality dropdown, and Controls/Credits pages.
/// Values are loaded every time the panel opens and saved when it closes.
public class OptionsMenu : MonoBehaviour {
    [Header("Pages")]
    [SerializeField] GameObject mainPage;
    [SerializeField] GameObject controlsPage;
    [SerializeField] GameObject creditsPage;

    [Header("Audio")]
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    [Header("Graphics")]
    [SerializeField] TMP_Dropdown qualityDropdown;

    [Header("Navigation")]
    [SerializeField] Button controlsButton;
    [SerializeField] Button creditsButton;
    [SerializeField] Button backButton;
    [SerializeField] Button controlsBackButton;
    [SerializeField] Button creditsBackButton;


    #region Setup
    void Awake() {
        // Sliders/dropdown > settings
        masterSlider.onValueChanged.AddListener(value => GameSettings.MasterVolume = value);
        musicSlider.onValueChanged.AddListener(value => GameSettings.MusicVolume = value);
        sfxSlider.onValueChanged.AddListener(value => GameSettings.SfxVolume = value);

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        qualityDropdown.onValueChanged.AddListener(index => GameSettings.QualityLevel = index);

        // Page navigation
        controlsButton.onClick.AddListener(() => ShowPage(controlsPage));
        creditsButton.onClick.AddListener(() => ShowPage(creditsPage));
        backButton.onClick.AddListener(Close);
        controlsBackButton.onClick.AddListener(() => ShowPage(mainPage));
        creditsBackButton.onClick.AddListener(() => ShowPage(mainPage));
    }

    void OnEnable() {
        // Show saved values without triggering the "changed" events
        masterSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);

        qualityDropdown.SetValueWithoutNotify(GameSettings.QualityLevel);
        qualityDropdown.RefreshShownValue();

        ShowPage(mainPage);
    }

    void OnDisable() { GameSettings.Save(); }
    #endregion


    #region Private Helpers
    void ShowPage(GameObject page) {
        mainPage.SetActive(page == mainPage);
        controlsPage.SetActive(page == controlsPage);
        creditsPage.SetActive(page == creditsPage);
    }

    void Close() { gameObject.SetActive(false); }
    #endregion
}
