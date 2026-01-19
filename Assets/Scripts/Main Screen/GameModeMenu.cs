using UnityEngine;
using UnityEngine.SceneManagement;

public class GameModeMenu : MonoBehaviour
{
    public AudioSource sfx;

    public void OnButtonClick(int isEnemyAI) {
        sfx.Play();
        if (isEnemyAI != 2) {
            PlayerPrefs.SetInt("isEnemyAI", isEnemyAI);
            SceneManager.LoadScene("CharacterSelection");
        }
        else {
            gameObject.SetActive(false);
        }
    }
}
