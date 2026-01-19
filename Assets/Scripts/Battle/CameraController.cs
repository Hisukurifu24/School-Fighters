using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour {
    [SerializeField] private Transform leftBound;
    [SerializeField] private Transform rightBound;

    public Transform player1;
    public Transform player2;

    private float boundX;

    private void Start() {
        Ray topRight = Camera.main.ScreenPointToRay(new Vector3(Screen.width, 0, 0));
        RaycastHit2D hit = Physics2D.Raycast(topRight.origin, topRight.direction);
        Debug.Log(hit.point.x);
        boundX = rightBound.transform.position.x - hit.point.x - 0.5f;
    }

    private void Update() {
        float targetX = (player1.position.x + player2.position.x) / 2;
        Debug.Log("target: " + targetX + " / clamp: " + boundX);
        targetX = Mathf.Clamp(targetX, -boundX, boundX);
        transform.position = new Vector3(targetX, transform.position.y, transform.position.z);

        float distance = Vector2.Distance(player1.position, player2.position);
        var verticalSize = Camera.main.orthographicSize * 2.0;
        var horizontalSize = verticalSize * Screen.width / Screen.height;
        if (distance > horizontalSize-1) {
            if(player1.position.x < player2.position.x) {
                player1.GetComponent<PlayerController>().canMoveLeft = false;
                player2.GetComponent<PlayerController>().canMoveRight = false;
            } else {
                player2.GetComponent<PlayerController>().canMoveLeft = false;
                player1.GetComponent<PlayerController>().canMoveRight = false;
            }
        } else {
            player1.GetComponent<PlayerController>().FreeMove();
            player2.GetComponent<PlayerController>().FreeMove();
        }
    }
}
