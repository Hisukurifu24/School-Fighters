using UnityEngine;
using UnityEngine.UI;

public class ConfirmButton : MonoBehaviour {
    public CharacterSelectionAudio sfx;
    public CharacterSelection cs;
    public Text selectionText;
    public int player;

    private bool isPressed = false;


    public void OnButtonClick() {
        if (!isPressed) {
            Press();
        }
        else {
            Unpress();
        }
    }

    private void Press() {
        if ((player == 1 && cs.currentSelected1 == -1) || (player == 2 && cs.currentSelected2 == -1)) {
            return;
        }
        isPressed = true;
        GetComponentInChildren<Text>().text = "ANNULLA";
        sfx.Play(selectionText.text);
        selectionText.text += "\nCONFERMATO";
        cs.Ready(player);
    }

    public void Unpress() {
        isPressed = false;
        GetComponentInChildren<Text>().text = "CONFERMA";
        selectionText.text = selectionText.text.Replace("\nCONFERMATO", "");
        cs.NotReady(player);
    }
}
