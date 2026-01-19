using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour {
    [SerializeField] AudioSource sfx;

    private void Update() {
        if (Input.anyKey) {
            sfx.Play();
            if (PlayerPrefs.GetInt("NeedTutorial", 1) == 1) {
                PlayerPrefs.SetInt("NeedTutorial", 0);
                SceneManager.LoadScene("Tutorial");
            }
            else {
                SceneManager.LoadScene("MainScreen");
            }
        }
    }
}
