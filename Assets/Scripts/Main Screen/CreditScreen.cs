using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class CreditScreen : MonoBehaviour {

    private VideoPlayer vp;

    private void Awake() {
        vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += OnVideoEnd;
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            OnVideoEnd(vp);
        }
    }

    private void OnVideoEnd(VideoPlayer vp) {
        SceneManager.LoadScene("MainScreen");
    }
}
