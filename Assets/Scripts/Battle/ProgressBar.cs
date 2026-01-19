using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour {
    private Slider slider;
    Color defaultColor;

    private void Awake() {
        slider = GetComponent<Slider>();
        defaultColor = slider.GetComponentInChildren<Image>().color;
    }


    public void SetMaxValue(float value) {
        slider.maxValue = value;
        slider.value = value;
    }

    public void SetValue(float value) {
        slider.value = value;
    }

    public void SetColor(Color c) {
        slider.GetComponentInChildren<Image>().color = c;
    }

    public void DefaultColor() {
        slider.GetComponentInChildren<Image>().color = defaultColor;
    }
}
