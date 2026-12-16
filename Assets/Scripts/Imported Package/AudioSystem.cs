using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(AudioSource))]
public class AudioSystem : MonoBehaviour {

    [Header("Basic Information")]
    [SerializeField, Range(0, 1)] float volume = 1;
    [SerializeField] List<AudioClip> audioClips = new();
    [SerializeField] AudioSystemManager.Group groupType;
    float volumePercentage = 1;

    [Header("")]
    [SerializeField] bool isLooping = false;
    [SerializeField] bool doesPlayOnAwake = false;
    AudioSource audioSource;

    [Tooltip("If you don't want any pitchVariation, keep both at 1")]
    [Header("Variation")]
    [SerializeField, Range(0, 2)] float minPitch = 1;
    [SerializeField, Range(0, 2)] float maxPitch = 1;

    // Setup
    void Start() {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = audioClips[0]; // clip defaulted to first clip
        AudioSystemManager.instance.AddToGroup(this, groupType);

        SetVolume(volume);

        SetLooping(isLooping);
        SetPlayOnAwake(doesPlayOnAwake);

        SetRandomPitch();

        if (doesPlayOnAwake) { Play(); }
    }


    // Playing
    /// <summary>
    /// This plays ONE instance of an audio (cuts the sound off if ran multiple times)
    /// </summary>
    public void Play() { SetRandomPitch(); audioSource.Play(); }

    // Playing Certain index
    /// <summary>
    /// This creates a Play instance of an audio (The sound overlaps if ran multiple times)
    /// </summary>
    public void PlayAtIndex(int index) { SetRandomPitch(); audioSource.PlayOneShot(audioClips[index], volume); }

    /// <summary>
    /// This creates a Play instance of an audio (The sound overlaps if ran multiple times)
    /// </summary>
    public void PlayOneShot() { SetRandomPitch(); audioSource.PlayOneShot(GetRandomAudioClip(), volume); }


    #region Private Setters and Getters
    // Setters
    void SetVolume(float newVolume) {
        audioSource.volume = volume = newVolume;
        audioSource.volume *= volumePercentage;
    }
    /// <summary>
    /// This should <b>only</b> be called in AudioSystemManager
    /// </summary>
    public void SetVolumePercentage(float newVolumeAffector) {
        volumePercentage = newVolumeAffector;
        SetVolume(volume);
    }

    void SetPlayOnAwake(bool newPlayOnAwake) { audioSource.playOnAwake = doesPlayOnAwake = newPlayOnAwake; }
    void SetLooping(bool newLoopingValue) { audioSource.loop = isLooping = newLoopingValue; }
    void SetRandomPitch() { audioSource.pitch = GetRandomPitch(); }

    // Getters
    AudioClip GetRandomAudioClip() { return audioClips[GetRandomAudioClipIndex()]; }

    float GetRandomPitch() { return Random.Range(minPitch, maxPitch); } // minInclusive maxInclusive
    int GetRandomAudioClipIndex() { return Random.Range(0, audioClips.Count); } // minInclusive maxExclusive
    #endregion

}
