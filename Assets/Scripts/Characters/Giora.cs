using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Giora : Character {
    [SerializeField] private BoxCollider2D rAbDownHitbox;
    [SerializeField] private BoxCollider2D lAbDownHitbox;
    [SerializeField] private GameObject rocketPrefab;

    private void Start() {
        characterName = "Giora";
        abilityCost = 600;
        abilityDownCost = 600;
        abilityAnimationTime = 1;
        abilityDownAnimationTime = .5f;
    }

    public override bool BasicAbility() {
        //Basic Action
        if(!base.BasicAbility()) { return false; }

        //Trigger the hitbox
        Player enemy = GetComponent<PlayerController>().GetEnemy();
        if (enemy.name == "Naletto") {
            enemy.GetComponent<PlayerController>().Stun(.5f);
            enemy.TakeDamage(200);
        }
        else {
            enemy.TakeDamage(125);
        }
        return true;
    }

    public override bool AbilityDown() {
        //Basic Action
        if (!base.AbilityDown()) { return false; }

        //Trigger the hitbox
        if (pc.Ability(lAbDownHitbox, rAbDownHitbox)) {
            Player enemy = GetComponent<PlayerController>().GetEnemy();
            enemy.TakeDamage(100);
            enemy.GetComponent<PlayerController>().Stun(2);
            return true;
        }
        return false;
    }

    public override bool UltimateAbility() {
        //Basic Acion
        base.UltimateAbility();

        return true;
    }

    public override void DoDamage() {
        base.DoDamage();

        GameObject rocket = Instantiate(rocketPrefab);
        rocket.GetComponent<Missile>().Initialize(GetComponent<PlayerController>().playerID, GetComponent<PlayerController>().GetEnemy(), 20, 500);
    }

}
