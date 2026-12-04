using UnityEngine;

/// Player settings (volume + quality) stored in PlayerPrefs.
/// Setting a value saves it AND applies it immediately.
public static class GameSettings {
    const string MasterKey = "Settings_MasterVolume";
    const string MusicKey = "Settings_MusicVolume";
    const string SfxKey = "Settings_SfxVolume";
    const string QualityKey = "Settings_Quality";

    #region Properties
    public static float MasterVolume {
        get => PlayerPrefs.GetFloat(MasterKey, 1f);
        set {
            PlayerPrefs.SetFloat(MasterKey, value);
            AudioListener.volume = value;
        }
    }

    public static float MusicVolume {
        get => PlayerPrefs.GetFloat(MusicKey, 1f);
        set {
            PlayerPrefs.SetFloat(MusicKey, value);
            ApplyAudioGroups();
        }
    }

    public static float SfxVolume {
        get => PlayerPrefs.GetFloat(SfxKey, 1f);
        set {
            PlayerPrefs.SetFloat(SfxKey, value);
            ApplyAudioGroups();
        }
    }

    public static int QualityLevel {
        get => PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
        set {
            int clamped = Mathf.Clamp(value, 0, QualitySettings.names.Length - 1);
            PlayerPrefs.SetInt(QualityKey, clamped);
            QualitySettings.SetQualityLevel(clamped, true);
        }
    }
    #endregion


    #region Applying
    ///Applies every saved setting. Called once when the game boots.
    public static void ApplyAll() {
        AudioListener.volume = MasterVolume;
        QualitySettings.SetQualityLevel(Mathf.Clamp(QualityLevel, 0, QualitySettings.names.Length - 1), true);
        ApplyAudioGroups();
    }

    /// Pushes Music/SFX volume to Aisha's AudioSystemManager, if the current scene has one.
    /// Called after every scene load.
    public static void ApplyAudioGroups() {
        AudioSystemManager manager = AudioSystemManager.instance;
        if (manager == null) return;

        manager.SetVolume(AudioSystemManager.Group.Music, MusicVolume);
        manager.SetVolume(AudioSystemManager.Group.SFX, SfxVolume);
    }

    ///Writes PlayerPrefs to disk (call when closing the options menu)
    public static void Save() { PlayerPrefs.Save(); }
    #endregion
}
