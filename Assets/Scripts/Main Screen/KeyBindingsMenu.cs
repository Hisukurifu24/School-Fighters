using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeyBindingsMenu : MonoBehaviour {
    [SerializeField] GameObject player1Binds;
    [SerializeField] GameObject player2Binds;
    [SerializeField] AudioSource sfx;

    private bool searchForKey;
    private string prefName;

    private void Start() {
        UpdateButtons();
    }

    private void Update() {
        if (searchForKey) {
            foreach(KeyCode k in System.Enum.GetValues(typeof(KeyCode))) {
                if (Input.GetKeyDown(k)) {
                    if(k == KeyCode.Escape) { searchForKey = false; }
                    else if(k == KeyCode.A || k==KeyCode.D || k==KeyCode.LeftArrow || k == KeyCode.RightArrow) {
                        Debug.Log("NON PUOI ASSEGNARE QUESTO TASTO");
                    }
                    else {
                        sfx.Play();
                        PlayerPrefs.SetString(prefName, k.ToString());
                        UpdateButtons();
                        searchForKey = false;
                    }
                }
            }
        }
    }

    private void UpdateButtons() {
        Button[] p1Binds = player1Binds.GetComponentsInChildren<Button>();
        Button[] p2Binds = player2Binds.GetComponentsInChildren<Button>();
        p1Binds[2].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Jump1", "W");
        p1Binds[3].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Crouch1", "S");
        p1Binds[4].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Punch1", "B");
        p1Binds[5].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Ability1", "N");
        p1Binds[6].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Ultimate1", "M");
        p2Binds[2].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Jump2", "UpArrow");
        p2Binds[3].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Crouch2", "DownArrow");
        p2Binds[4].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Punch2", "Keypad1");
        p2Binds[5].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Ability2", "Keypad2");
        p2Binds[6].GetComponentInChildren<Text>().text = PlayerPrefs.GetString("Ultimate2", "Keypad3");
    }

    public void OnNewKeyBind(string pName) {
        searchForKey = true;
        prefName = pName;
    }

    public void OnBack() {
        sfx.Play();
        gameObject.SetActive(false);
    }
}
