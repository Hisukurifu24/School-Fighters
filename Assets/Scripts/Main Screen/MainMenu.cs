using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioSource sfx;
    public GameObject optionMenu;
    public GameObject gameModeMenu;

    public void OnButtonClick(GameObject button) {
        sfx.Play();
        switch (button.name) {
            case "Gioca":
                gameModeMenu.SetActive(true);
                break;
            case "Opzioni":
                optionMenu.SetActive(true);
                break;
            case "Credits":
                SceneManager.LoadSceneAsync("Credits");
                break;
            case "Esci":
                Application.Quit();
                Debug.Log("Quit");
                break;
            default:
                Debug.LogError("Pulsante non trovato. Nome cambiato?");
                break;
        }
    }
}
