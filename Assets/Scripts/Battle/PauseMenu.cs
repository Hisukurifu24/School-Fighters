using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour {
    public AudioSource sfx;

    public void OnButtonClick(GameObject button) {
        sfx.Play();
        switch (button.name) {
            case "Riprendi":
                GameManager.Instance.ResumeGame();
                break;
            case "Riavvia":
                SceneManager.LoadSceneAsync("Battle");
                GameManager.Instance.ResumeGame();
                break;
            case "Selezione Personaggi":
                SceneManager.LoadSceneAsync("CharacterSelection");
                GameManager.Instance.ResumeTime();
                break;
            case "Torna al Menu":
                SceneManager.LoadSceneAsync("MainScreen");
                GameManager.Instance.ResumeTime();
                break;
            default:
                Debug.LogError("Pulsante non trovato. Nome cambiato?");
                break;
        }
    }
}
