using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    public void SetMasterVolume(float level)
    {
        // audioMixer.SetFloat("masterVolume", level);
        audioMixer.SetFloat("masterVolume", Mathf.Log10(level) * 20f); // Min Value : 0.0001 Max Value : 1
    }

    public void SetSoundFXVolume(float level)
    {
        // audioMixer.SetFloat("sfxVolume", level);
        audioMixer.SetFloat("sfxVolume", Mathf.Log10(level) * 20f); // Min Value : 0.0001 Max Value : 1
    }

    public void SetBGMVolume(float level)
    {
        // audioMixer.SetFloat("bgmVolume", level);
        audioMixer.SetFloat("bgmVolume", Mathf.Log10(level) * 20f); // Min Value : 0.0001 Max Value : 1
    }
}
