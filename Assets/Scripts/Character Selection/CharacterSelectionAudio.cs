using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSelectionAudio : MonoBehaviour
{
    List<AudioSource> sfxs = new List<AudioSource>();

    private void Start() {
        foreach(AudioSource a in GetComponentsInChildren<AudioSource>()) {
            sfxs.Add(a);
        }
    }

    public void Play(string audioSourceName) {
        foreach(AudioSource sfx in sfxs) {
            if(sfx.name == audioSourceName) {
                sfx.Play();
                return;
            }
        }
    }

    public bool IsPlaying() {
        foreach (AudioSource sfx in sfxs) {
            if (sfx.isPlaying) {
                return true;
            }
        }
        return false;
    }
}
