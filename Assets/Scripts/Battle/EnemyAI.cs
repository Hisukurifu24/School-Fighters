using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour {
    public float horInput;
    public bool punch;
    public bool ability;
    public bool ult;
    private bool cooldown;

    // Update is called once per frame
    void Update() {
        //Move Towards Player
        if (GetComponent<PlayerController>().GetEnemy().transform.position.x + 2.5f < transform.position.x) {
            horInput = -1;
        }
        else if (transform.position.x < GetComponent<PlayerController>().GetEnemy().transform.position.x - 2.5f) {
            horInput = 1;
        }
        else {
            horInput = 0;
        }

        //If in front of the player
        if (horInput == 0 && !cooldown) {
            //if ult ready => ult
            if (GetComponent<Player>().IsUltimateReady()) {
                ult = true;
            }
            //else do something random
            else {
                switch (Random.Range(0, 2)) {
                    case 0:
                        punch = true;
                        break;
                    case 1:
                        ability = true;
                        break;
                }
            }
        }
    }

    public void Cooldown() {
        punch = false;
        ability = false;
        ult = false;
        StartCoroutine(StartCooldown());
    }

    private IEnumerator StartCooldown() {
        cooldown = true;
        yield return new WaitForSeconds(1);
        cooldown = false;
    }
}
