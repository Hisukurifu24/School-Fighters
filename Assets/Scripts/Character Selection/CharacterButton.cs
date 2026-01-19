using UnityEngine;
using UnityEngine.UI;

public class CharacterButton : MonoBehaviour
{
    public AudioSource sfx;
    public CharacterSelection cs;
    public Text selectionText;
    public Image selectionImage;
    public ConfirmButton confirmButton;
    public int player;

    private Sprite[] characters;

    private void Awake() {
        characters = Resources.LoadAll<Sprite>("Images/Kamaes");
    }

    public void OnButtonClick(GameObject button) {
        while(button.name == "Random" || !button.activeSelf) {
            button = transform.GetChild(Random.Range(0, transform.childCount)).gameObject;
        }
        sfx.Play();
        Clear();
        if(player == 1) {
            button.GetComponent<Image>().color = Color.red;
            cs.currentSelected1 = button.transform.GetSiblingIndex();
        }
        else {
            button.GetComponent<Image>().color = Color.blue;
            cs.currentSelected2 = button.transform.GetSiblingIndex();
        }
        selectionText.text = button.name;
        selectionImage.enabled = true;
        selectionImage.sprite = GetSprite(selectionText.text);
        cs.NotReady(player);
    }

    private void Clear() {
        Image[] images = GetComponentsInChildren<Image>();
        foreach(Image i in images) {
            i.color = Color.white;
        }
        confirmButton.Unpress();
    }

    private Sprite GetSprite(string selectionName) {
        foreach(Sprite s in characters) {
            if (s.name.Contains(selectionName)) {
                return s;
            }
        }
        return null;
    }
}
