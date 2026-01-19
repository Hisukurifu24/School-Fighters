using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameMenu : MonoBehaviour {
    public AudioSource sfx;

    public void OnButtonClick(int button) {
        sfx.Play();
        switch (button) {
            case 0:
                SceneManager.LoadSceneAsync("MainScreen");
                GameManager.Instance.ResumeTime();
                break;
            case 1:
                SceneManager.LoadSceneAsync("CharacterSelection");
                GameManager.Instance.ResumeTime();
                break;
            case 2:
                Application.Quit();
                break;
            case 3:
                SceneManager.LoadSceneAsync("Battle");
                GameManager.Instance.ResumeGame();
                break;
            default:
                Debug.LogError("EndGameUI: Bottone non trovato");
                break;
        }
    }
}
