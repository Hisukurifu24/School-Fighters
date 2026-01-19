using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDTutorialMenu : MonoBehaviour
{
    [Header("HUD ELEMENT")]
    [SerializeField] Image image;
    [SerializeField] Text text;
    [SerializeField] AudioSource sfx;

    [Header("OTHER")]
    [SerializeField] Sprite hudHP;
    [SerializeField] Sprite hudStamina;
    [SerializeField] Sprite hudUltimate;
    [SerializeField] Sprite hudTime;

    private int step = 0;

    public void OnButtonClick() {
        sfx.Play();
        step++;
        switch (step) {
            case 1:
                image.sprite = hudHP;
                text.text = "QUESTA È LA BARRA DELLA VITA\n\n" +
                    "Quando subisci un colpo perderai vita.\n" +
                    "A questo punto la vita si rigenererà lentamente, a meno che tu non subisca un altro colpo.";
                break;
            case 2:
                image.sprite = hudStamina;
                text.text = "QUESTA È LA BARRA DELLA STAMINA\n\n" +
                    "Quando effettui un pugno oppure un'abilità consumi stamina.\n" +
                    "La stamina si rigenera velocemente nel tempo.";
                break;
            case 3:
                image.sprite = hudUltimate;
                text.text = "QUESTA È LA BARRA DELLA ULTIMATE\n\n" +
                    "Si carica lentamente nel tempo, inoltre si carica quando metti a segno delle abilità.\n" +
                    "Quando la barra si illumina significa che la mossa è pronta!\n" +
                    "La ultimate è l'abilità che molto probabilmente decide la partita,\n" +
                    "cerca di ottenerla più in fretta del tuo avversario!";
                break;
            case 4:
                image.sprite = hudTime;
                text.text = "QUESTO È L'INDICATORE DEL TEMPO\n\n" +
                    "Se nessuno dei due giocatori riesce a mettere K.O. l'altro entro la fine del tempo,\n" +
                    "vincerà il giocatore con più vita rimasta.";
                break;
            case 5:
                image.gameObject.SetActive(false);
                text.text = "Perfetto. È tutto.\nBUON DIVERTIMENTO!";
                break;
            case 6:
                SceneManager.LoadScene("MainScreen");
                break;
        }
    }
}
