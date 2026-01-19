using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour {
    public Sprite icon;

    [SerializeField] private float currentHp = 1000;
    [SerializeField] private float regenerableHp = 1000;
    [SerializeField] private float energy = 1000;
    [SerializeField] private float ultimateBar = 0;

    public float GetHealth() {
        return currentHp;
    }
    public float GetRegenerableHealth() {
        return regenerableHp;
    }
    public float GetEnergy() {
        return energy;
    }
    public float GetUltimateEnergy() {
        return ultimateBar;
    }

    public void TakeDamage(float amount) {
        //Play SFX
        GameManager.Instance.PlayHitSFX(name);

        regenerableHp = currentHp;
        currentHp -= amount;
        AddEnergy(100);
        if (currentHp <= 0) {
            StartCoroutine(Die());
        }
    }

    public bool UseEnergy(float amount) {
        if (energy >= amount) {
            energy -= amount;
            return true;
        }
        return false;
    }

    public void AddEnergy(float amount) {
        energy += amount;
        energy = Mathf.Clamp(energy, 0, 1000);
    }

    private void Start() {
        StartCoroutine(RegenHp());
        StartCoroutine(RegenEnergy());
        StartCoroutine(LoadUltimate());
    }

    private IEnumerator RegenHp() {
        while (true) {
            yield return new WaitForSeconds(.2f);
            if (currentHp < regenerableHp) {
                currentHp++;
            }
        }
    }

    private IEnumerator RegenEnergy() {
        while (true) {
            yield return new WaitForSeconds(.025f);
            if (energy < 1000) {
                energy += 10;
            }
        }
    }

    private IEnumerator LoadUltimate() {
        while (true) {
            yield return new WaitForSeconds(.5f);
            if (ultimateBar < 100) {
                AddUltimateBarEnegy(1);
            }
        }
    }

    public IEnumerator Die() {
        GameManager.Instance.musicSource.Stop();
        GameManager.Instance.gameOverSfx.Play();

        GetComponent<PlayerController>().StartAnimation("IsMatchOver", 5);
        GetComponent<PlayerController>().GetEnemy().GetComponent<PlayerController>().StartAnimation("IsMatchOver", 5);
        GetComponent<PlayerController>().GetEnemy().GetComponent<PlayerController>().StartAnimation("HasWon", 5);

        GameManager.Instance.PauseTime();
        yield return new WaitForSecondsRealtime(2);
        GameManager.Instance.EndGame(GetComponent<PlayerController>().GetEnemy());
    }

    public void AddUltimateBarEnegy(float amount) {
        ultimateBar += amount;
        ultimateBar = Mathf.Clamp(ultimateBar, 0, 100);
    }
    public bool IsUltimateReady() {
        return ultimateBar == 100;
    }
}
