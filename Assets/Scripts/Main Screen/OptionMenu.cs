using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public class OptionMenu : MonoBehaviour {
    [Header("AUDIO")]
    [SerializeField] private AudioMixer general;
    [Space(5)]
    [SerializeField] private Slider generalSlider;
    [SerializeField] private Text generalPercentText;
    [Space(5)]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Text musicPercentText;
    [Space(5)]
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Text sfxPercentText;

    [Header("VIDEO")]
    [SerializeField] private Dropdown resDropdown;
    [SerializeField] private Dropdown screenDropdown;

    [Header("OTHER")]
    [SerializeField] private AudioSource sfx;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button keybindsButton;
    [SerializeField] private GameObject promptPanel;
    [SerializeField] private GameObject keybindsMenu;
    [SerializeField] private Toggle tutorialToggle;

    private bool promptDeclined;

    private void Start() {
        generalSlider.onValueChanged.AddListener(GeneralAudio);
        musicSlider.onValueChanged.AddListener(MusicAudio);
        sfxSlider.onValueChanged.AddListener(SfxAudio);
        resDropdown.onValueChanged.AddListener(OnResolutionChange);
        screenDropdown.onValueChanged.AddListener(OnScreenModeChange);
        closeButton.onClick.AddListener(Close);
        keybindsButton.onClick.AddListener(OpenKeybindsMenu);
        tutorialToggle.onValueChanged.AddListener(ToggleTutorial);

        List<string> allRes = new List<string>();
        foreach (Resolution res in Screen.resolutions) {
            allRes.Add(res.ToString());
        }
        resDropdown.AddOptions(allRes);
        string currentWindowSize = Screen.width + " x " + Screen.height + " @ " + Screen.currentResolution.refreshRate + "Hz";
        for (int i = 0; i < resDropdown.options.Count; i++) {
            if (resDropdown.options[i].text == currentWindowSize) {
                promptDeclined = true;
                resDropdown.value = i;
            }
        }
        if (Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen) { screenDropdown.value = 0; }
        else if (Screen.fullScreenMode == FullScreenMode.FullScreenWindow) { screenDropdown.value = 1; }
        else { screenDropdown.value = 2; }

        tutorialToggle.isOn = PlayerPrefs.GetInt("NeedTutorial", 1) == 1;
    }

    public void GeneralAudio(float value) {
        general.SetFloat("MasterVolume", value == 0 ? -100 : Mathf.Log10(value) * 30);
        generalPercentText.text = (int)(value * 100) + "%";
    }
    public void MusicAudio(float value) {
        general.SetFloat("MusicVolume", value == 0 ? -100 : Mathf.Log10(value) * 30);
        musicPercentText.text = (int)(value * 100) + "%";
    }
    public void SfxAudio(float value) {
        general.SetFloat("SfxVolume", value == 0 ? -100 : Mathf.Log10(value) * 30);
        sfxPercentText.text = (int)(value * 100) + "%";
    }

    private void OnResolutionChange(int value) {
        ChangeResolution(value, true);
    }

    private void OnScreenModeChange(int value) {
        switch (value) {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                resDropdown.value = GetResValue(Screen.currentResolution);
                break;
            case 1:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                resDropdown.value = GetResValue(Screen.currentResolution);
                break;
            default:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }
    }

    private void ChangeResolution(int value, bool promptRequired = false) {
        string resString = resDropdown.options[value].text;
        string[] splits = resString.Split('x', '@', 'H');
        int width = int.Parse(splits[0]);
        int height = int.Parse(splits[1]);
        int refRate = int.Parse(splits[2]);
        Debug.Log("Nuova risoluzione: " + width + "x" + height + " " + refRate);

        Resolution prevRes = Screen.currentResolution;
        Screen.SetResolution(width, height, Screen.fullScreenMode, refRate);

        if (promptRequired && !promptDeclined) {
            promptPanel.SetActive(true);
            StartCoroutine(ConfirmPrompt(prevRes));
        }
        if (promptDeclined) { promptDeclined = false; }
    }

    private IEnumerator ConfirmPrompt(Resolution res) {
        int time = 10;
        while (time > 0) {
            if (promptDeclined) {
                promptDeclined = false;
                break;
            }
            yield return new WaitForSeconds(1);
            time--;
        }
        promptPanel.SetActive(false);
        promptDeclined = true;
        resDropdown.value = GetResValue(res);
    }

    private int GetResValue(Resolution res) {
        for (int i = 0; i < resDropdown.options.Count; i++) {
            if (resDropdown.options[i].text == res.ToString()) { return i; }
        }
        return resDropdown.options.Count - 1;
    }

    public void OnPromptButtonClick(bool confirmed) {
        promptPanel.SetActive(false);
        if (confirmed) { StopAllCoroutines(); }
        else { promptDeclined = true; }
    }

    private void OpenKeybindsMenu() {
        sfx.Play();
        keybindsMenu.SetActive(true);
    }

    private void Close() {
        sfx.Play();
        gameObject.SetActive(false);
    }

    private void ToggleTutorial(bool value) {
        PlayerPrefs.SetInt("NeedTutorial", value ? 1 : 0);
    }

    public void LaunchTutorial() {
        sfx.Play();
        SceneManager.LoadScene("Tutorial");
    }
}
