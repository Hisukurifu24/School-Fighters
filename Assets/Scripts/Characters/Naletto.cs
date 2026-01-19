using System.Collections;
using UnityEngine;

public class Naletto : Character {
    [SerializeField] private BoxCollider2D rKickHitbox;
    [SerializeField] private BoxCollider2D lKickHitbox;
    [SerializeField] private BoxCollider2D rPunchDownHitbox;
    [SerializeField] private BoxCollider2D lPunchDownHitbox;

    private void Start() {
        characterName = "Naletto";
        abilityCost = 600;
        abilityDownCost = 600;
        abilityAnimationTime = .2f;
        abilityDownAnimationTime = .2f;
    }

    public override bool BasicAbility() {
        //Basic Action
        if (!base.BasicAbility()) { return false; }

        //Trigger the hitbox
        if (pc.Ability(lKickHitbox, rKickHitbox)) {
            Player enemy = GetComponent<PlayerController>().GetEnemy();
            enemy.TakeDamage(150);
            enemy.GetComponent<PlayerController>().Stun(1);
            enemy.GetComponent<Rigidbody2D>().AddForce((transform.position.x < enemy.transform.position.x ? Vector2.right : Vector2.left) * 1000, ForceMode2D.Impulse);
            return true;
        }
        return false;
    }

    public override bool AbilityDown() {
        //Basic Action
        if (!base.AbilityDown()) { return false; }

        //Trigger the hitbox
        if (pc.Ability(lPunchDownHitbox, rPunchDownHitbox)) {
            Player enemy = GetComponent<PlayerController>().GetEnemy();
            enemy.TakeDamage(100);
            enemy.GetComponent<PlayerController>().Stun(1);
            enemy.GetComponent<Rigidbody2D>().AddForce((transform.position.x < enemy.transform.position.x ? Vector2.right : Vector2.left) * 1000, ForceMode2D.Impulse);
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

        Player enemy = GetComponent<PlayerController>().GetEnemy();
        enemy.TakeDamage(enemy.GetHealth() - 1);
    }
}
