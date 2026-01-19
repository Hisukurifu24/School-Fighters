using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class GameManager : MonoBehaviour {
    #region SINGLETON PATTERN
    public static GameManager _instance;
    public static GameManager Instance {
        get {
            if (_instance == null) {
                _instance = GameObject.FindObjectOfType<GameManager>();

                if (_instance == null) {
                    GameObject container = new GameObject("Bicycle");
                    _instance = container.AddComponent<GameManager>();
                }
            }

            return _instance;
        }
    }
    #endregion

    public GameObject[] characters;

    [Header("General")]
    public Transform spawnPoint1;
    public Transform spawnPoint2;
    public GameObject player1;
    public GameObject player2;
    public LayerMask whatIsPlayer1;
    public LayerMask whatIsPlayer2;

    [Header("Audio")]
    public AudioSource audioSource1;
    public AudioSource audioSource2;
    public AudioSource gameOverSfx;
    public AudioSource victorySfx;
    public AudioSource musicSource;
    public AudioClip[] sfxUltimates;
    public AudioClip[] sfxAbilities;
    public AudioClip[] sfxAbilitiesDown;
    public AudioClip[] sfxPunches;
    public AudioClip[] sfxHits;
    public AudioClip[] sfxWins;

    [Header("Video")]
    public VideoPlayer videoPlayer;
    public VideoClip[] videoUltimates;

    [Header("UI Pause Menu")]
    public GameObject pauseMenu;

    [Header("UI EndGame Menu")]
    public GameObject endGameMenu;

    [Header("UI Ultimate Animation")]
    public GameObject canvas2;

    [Header("UI Match")]
    public ProgressBar hpBar1;
    public ProgressBar hpRegBar1;
    public ProgressBar staminaBar1;
    public ProgressBar ultimateBar1;
    public ProgressBar hpBar2;
    public ProgressBar hpRegBar2;
    public ProgressBar staminaBar2;
    public ProgressBar ultimateBar2;
    [Space(5)]
    public Image image1;
    public Image image2;
    [Space(5)]
    public Text timeUI;
    private int time;

    private void Awake() {
        sfxUltimates = Resources.LoadAll<AudioClip>("Sounds/SFX/Ultimates");
        sfxAbilities = Resources.LoadAll<AudioClip>("Sounds/SFX/Abilities");
        sfxAbilitiesDown = Resources.LoadAll<AudioClip>("Sounds/SFX/AbilitiesDown");
        sfxPunches = Resources.LoadAll<AudioClip>("Sounds/SFX/Punches");
        sfxHits = Resources.LoadAll<AudioClip>("Sounds/SFX/Hits");
        sfxWins = Resources.LoadAll<AudioClip>("Sounds/SFX/Wins");

        videoUltimates = Resources.LoadAll<VideoClip>("Videos/Ultimates");
        videoPlayer.loopPointReached += StopVideo;
    }

    private void Start() {
        Cursor.visible = false;

        int selection1 = PlayerPrefs.GetInt("character1");
        int selection2 = PlayerPrefs.GetInt("character2");
        bool isEnemyAI = PlayerPrefs.GetInt("isEnemyAI")==1;
        player1 = Instantiate(characters[selection1], spawnPoint1.position, Quaternion.identity);
        player2 = Instantiate(characters[selection2], spawnPoint2.position, Quaternion.identity);
        if (isEnemyAI) { player2.AddComponent<EnemyAI>(); }
        Camera.main.GetComponent<CameraController>().player1 = player1.transform;
        Camera.main.GetComponent<CameraController>().player2 = player2.transform;
        player1.GetComponent<PlayerController>().Initialize(1, player2.GetComponent<Player>(), whatIsPlayer2);
        player2.GetComponent<PlayerController>().Initialize(2, player1.GetComponent<Player>(), whatIsPlayer1, isEnemyAI);
        player1.name = characters[selection1].name;
        player2.name = characters[selection2].name;

        hpBar1.SetMaxValue(player1.GetComponent<Player>().GetHealth());
        hpRegBar1.SetMaxValue(player1.GetComponent<Player>().GetRegenerableHealth());
        staminaBar1.SetMaxValue(player1.GetComponent<Player>().GetEnergy());
        ultimateBar1.SetMaxValue(100);
        hpBar2.SetMaxValue(player2.GetComponent<Player>().GetHealth());
        hpRegBar2.SetMaxValue(player2.GetComponent<Player>().GetRegenerableHealth());
        staminaBar2.SetMaxValue(player2.GetComponent<Player>().GetEnergy());
        ultimateBar2.SetMaxValue(100);

        image1.sprite = player1.GetComponent<Player>().icon;
        image2.sprite = player2.GetComponent<Player>().icon;

        SetTime(120);
        StartCoroutine(StartTime());
    }

    private void Update() {
        hpBar1.SetValue(player1.GetComponent<Player>().GetHealth());
        hpRegBar1.SetValue(player1.GetComponent<Player>().GetRegenerableHealth());
        staminaBar1.SetValue(player1.GetComponent<Player>().GetEnergy());
        ultimateBar1.SetValue(player1.GetComponent<Player>().GetUltimateEnergy());
        hpBar2.SetValue(player2.GetComponent<Player>().GetHealth());
        hpRegBar2.SetValue(player2.GetComponent<Player>().GetRegenerableHealth());
        staminaBar2.SetValue(player2.GetComponent<Player>().GetEnergy());
        ultimateBar2.SetValue(player2.GetComponent<Player>().GetUltimateEnergy());

        if (player1.GetComponent<Player>().GetUltimateEnergy() == 100) {
            ultimateBar1.SetColor(Color.magenta);
        }
        else {
            ultimateBar1.DefaultColor();
        }
        if (player2.GetComponent<Player>().GetUltimateEnergy() == 100) {
            ultimateBar2.SetColor(Color.magenta);
        }
        else {
            ultimateBar2.DefaultColor();
        }
    }

    private IEnumerator StartTime() {
        while (true) {
            yield return new WaitForSeconds(1);
            SetTime(time - 1);
            if (time == 0) {
                if (player1.GetComponent<Player>().GetHealth() < player2.GetComponent<Player>().GetHealth()) {
                    StartCoroutine(player1.GetComponent<Player>().Die());
                } else {
                    StartCoroutine(player2.GetComponent<Player>().Die());
                }
                break;
            }
        }
    }

    private void SetTime(int value) {
        time = value;
        timeUI.text = time.ToString();
    }

    public void PlayUltimateSFX(string characterName) {
        PlaySFX(sfxUltimates, characterName);
    }

    public void PlayAbilitySFX(string characterName) {
        PlaySFX(sfxAbilities, characterName);
    }

    public void PlayAbilityDownSFX(string characterName) {
        PlaySFX(sfxAbilitiesDown, characterName);
    }

    public void PlayPunchSFX(string characterName) {
        PlaySFX(sfxPunches, characterName);
    }

    public void PlayHitSFX(string characterName) {
        PlaySFX(sfxHits, characterName);
    }

    private void PlaySFX(AudioClip[] sfxList, string characterName) {
        List<AudioClip> aux = new List<AudioClip>();
        foreach (AudioClip a in sfxList) {
            if (a.name.Contains(characterName)) {
                aux.Add(a);
            }
        }
        if (aux.Count == 0) {
            Debug.LogWarning(characterName + " ha degli sfx mancanti!");
            return;
        }
        int randomIndex = Random.Range(0, aux.Count);
        if (!audioSource1.isPlaying) {
            audioSource1.clip = aux[randomIndex];
            audioSource1.Play();
        } else if(!audioSource2.isPlaying) {
            audioSource2.clip = aux[randomIndex];
            audioSource2.PlayDelayed(1);
        }
    }

    public void PlayVideo(string characterName) {
        PauseTime();
        foreach (VideoClip a in videoUltimates) {
            if (a.name.Contains(characterName)) {
                canvas2.SetActive(true);
                videoPlayer.clip = a;
                videoPlayer.Play();
            }
        }
    }

    private void StopVideo(VideoPlayer vp) {
        canvas2.SetActive(false);
        ResumeTime();
    }

    public void PauseTime() {
        Time.timeScale = 0;
    }

    public void ResumeTime() {
        Time.timeScale = 1;
    }

    public void PauseGame() {
        PauseTime();
        pauseMenu.SetActive(true);
        Cursor.visible = true;
    }

    public void ResumeGame() {
        ResumeTime();
        pauseMenu.SetActive(false);
        Cursor.visible = false;
    }

    public void EndGame(Player winner) {
        victorySfx.Play();

        endGameMenu.SetActive(true);
        endGameMenu.GetComponentInChildren<Text>().text = winner.name.ToUpper() + " HA VINTO!";
        Cursor.visible = true;
        PlaySFX(sfxWins, winner.name);
    }
}
