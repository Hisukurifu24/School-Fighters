using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelection : MonoBehaviour {
    public AudioSource sfx;
    public CharacterSelectionAudio csAudio;
    public int currentSelected1 = -1;
    public int currentSelected2 = -1;
    public Sprite[] icons;

    private bool ready1 = false;
    private bool ready2 = false;

    private void Awake() {
        icons = Resources.LoadAll<Sprite>("Images/Icons");
    }

    private void Start() {
        currentSelected1 = -1;
        currentSelected2 = -1;
    }

    public void Ready(int player) {
        if (player == 1) { ready1 = true; }
        else { ready2 = true; }

        if (ready1 && ready2) {
            PlayerPrefs.SetInt("character1", currentSelected1);
            PlayerPrefs.SetInt("character2", currentSelected2);
            if (csAudio.IsPlaying()) {
                StartCoroutine(LoadSceneAfterSFX());
            }
            else {
                SceneManager.LoadScene("Battle");
            } 
        }
    }

    public void NotReady(int player) {
        if (player == 1) { ready1 = false; }
        else { ready2 = false; }
    }

    private IEnumerator LoadSceneAfterSFX() {
        while (true) {
            yield return new WaitForSeconds(.25f);
            if (!csAudio.IsPlaying()) {
                break;
            }
        }
        SceneManager.LoadScene("Battle");
    }

    public void Back() {
        sfx.Play();
        SceneManager.LoadScene("MainScreen");
    }
}
