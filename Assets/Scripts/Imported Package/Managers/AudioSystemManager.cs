using UnityEngine;
using System.Collections.Generic;
using System;

public class AudioSystemManager : MonoBehaviour {
    public static AudioSystemManager instance;

    List<AudioGroups> audioGroups;
    [Serializable]
    class AudioGroups {
        public readonly Group currentGroup;
        public List<AudioSystem> audioSystems;
        public float volumePercentage;

        public static int amount = 0;

        public AudioGroups() {
            currentGroup = (Group)amount;
            audioSystems = new();
            volumePercentage = 1;
            amount++;
        }

        public void Add(AudioSystem newAudioSystem) { audioSystems.Add(newAudioSystem); }
    }

    // UPDATE THESE IF MORE GROUPS ARE WANTED
    public enum Group {
        SFX = 0,
        Music = 1
    }

    // SETUP
    void Awake() {
        if (instance == null) instance = this;
        else {
            Debug.LogWarning("A duplicate AudioSystemManager was found on" + gameObject + ". Deleting Self.");
            Destroy(this);
        }

        SetAudioGroups();
    }

    /// <summary>
    /// This should <b>only</b> be called when the <b>settings</b> change the global volume percentage
    /// </summary>
    public void SetVolume(Group audioGroup, float value) {
        audioGroups[(int)audioGroup].volumePercentage = value;
        UpdateVolumePercentage();
    }

    /// <summary>
    /// This should <b>only</b> be called in AudioSystems
    /// </summary>
    public void AddToGroup(AudioSystem self, Group group) { audioGroups[(int)group].Add(self); }



    #region Private Helper Functions - No need to touch
    void UpdateVolumePercentage() {
        foreach (AudioGroups audioGroup in audioGroups) {
            foreach (AudioSystem audioSystem in audioGroup.audioSystems) {
                audioSystem.SetVolumePercentage(audioGroup.volumePercentage);
            }
        }
    }

    void SetAudioGroups() {
        int size = Enum.GetValues(typeof(Group)).Length;
        audioGroups = new List<AudioGroups>();

        for (int i = 0; i <= size; i++) {
            audioGroups.Add(new AudioGroups());
        }
    }
    #endregion

}
