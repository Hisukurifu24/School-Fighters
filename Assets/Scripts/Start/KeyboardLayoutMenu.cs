using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardLayoutMenu : MonoBehaviour
{
    [SerializeField] AudioSource sfx;
    [SerializeField] GameObject nextScreen;

    public void OnButtonClick(int size) {
        sfx.Play();
        switch (size) {
            case 1:
                PlayerPrefs.SetString("MovementAxis1", "Horizontal1");
                PlayerPrefs.SetString("Jump1", "W");
                PlayerPrefs.SetString("Crouch1", "S");
                PlayerPrefs.SetString("Punch1", "B");
                PlayerPrefs.SetString("Ability1", "N");
                PlayerPrefs.SetString("Ultimate1", "M");
                PlayerPrefs.SetString("MovementAxis2", "Horizontal2");
                PlayerPrefs.SetString("Jump2", "UpArrow");
                PlayerPrefs.SetString("Crouch2", "DownArrow");
                PlayerPrefs.SetString("Punch2", "Keypad1");
                PlayerPrefs.SetString("Ability2", "Keypad2");
                PlayerPrefs.SetString("Ultimate2", "Keypad3");
                break;
            case 2:
                PlayerPrefs.SetString("MovementAxis1", "Horizontal1");
                PlayerPrefs.SetString("Jump1", "W");
                PlayerPrefs.SetString("Crouch1", "S");
                PlayerPrefs.SetString("Punch1", "B");
                PlayerPrefs.SetString("Ability1", "N");
                PlayerPrefs.SetString("Ultimate1", "M");
                PlayerPrefs.SetString("MovementAxis2", "Horizontal2");
                PlayerPrefs.SetString("Jump2", "UpArrow");
                PlayerPrefs.SetString("Crouch2", "DownArrow");
                PlayerPrefs.SetString("Punch2", KeyCode.Comma.ToString());
                PlayerPrefs.SetString("Ability2", KeyCode.Period.ToString());
                PlayerPrefs.SetString("Ultimate2", KeyCode.Minus.ToString());
                break;
            case 3:
                PlayerPrefs.SetString("MovementAxis1", "Horizontal1");
                PlayerPrefs.SetString("Jump1", "W");
                PlayerPrefs.SetString("Crouch1", "S");
                PlayerPrefs.SetString("Punch1", "X");
                PlayerPrefs.SetString("Ability1", "C");
                PlayerPrefs.SetString("Ultimate1", "V");
                PlayerPrefs.SetString("MovementAxis2", "Horizontal3");
                PlayerPrefs.SetString("Jump2", "I");
                PlayerPrefs.SetString("Crouch2", "K");
                PlayerPrefs.SetString("Punch2", KeyCode.Comma.ToString());
                PlayerPrefs.SetString("Ability2", KeyCode.Period.ToString());
                PlayerPrefs.SetString("Ultimate2", KeyCode.Minus.ToString());
                break;
            default:
                Debug.LogError("KeyboardLayoutMenu, bottone non trovato");
                break;
        }
        nextScreen.SetActive(true);
    }
}
