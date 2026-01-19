using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    protected Player player;
    protected PlayerController pc;
    protected string characterName;
    protected float abilityCost;
    protected float abilityDownCost;
    protected float abilityAnimationTime;
    protected float abilityDownAnimationTime;

    private void Awake() {
        player = GetComponent<Player>();
        pc = GetComponent<PlayerController>();
    }

    virtual public bool BasicAbility() {
        if (!player.UseEnergy(abilityCost)) {
            return false;
        }

        //Block the player from doing anything else
        pc.isMakingAnAbility = true;

        //Play Animation
        pc.StartAnimation("IsAbility", abilityAnimationTime);

        //Play SFX
        GameManager.Instance.PlayAbilitySFX(characterName);

        return true;
    }

    virtual public bool AbilityDown() {
        if (!player.UseEnergy(abilityDownCost)) {
            return false;
        }

        //Block the player from doing anything else
        pc.isMakingAnAbility = true;

        //Play Animation
        pc.StartAnimation("IsAbility", abilityDownAnimationTime);

        //Play SFX
        GameManager.Instance.PlayAbilityDownSFX(characterName);

        return true;
    }

    virtual public bool UltimateAbility() {
        //Consume player ultimate bar
        player.AddUltimateBarEnegy(-100);

        //Block the player from doing anything else
        pc.isMakingAnAbility = true;

        //Play Video
        GameManager.Instance.PlayVideo(characterName);

        //Play SFX
        GameManager.Instance.PlayUltimateSFX(characterName);

        //Annihilate enemy player
        StartCoroutine(WaitForVideo());

        return true;
    }

    public IEnumerator WaitForVideo() {
        //Wait for Ultimate Video to end
        while (Time.timeScale == 0) {
            yield return new WaitForSecondsRealtime(.25f);
            Debug.Log("Timescale = " + Time.timeScale);
        }
        DoDamage();
    }

    public virtual void DoDamage() {
        //Do something

        //Unlock Player
        pc.isMakingAnAbility = false;
    }

    
}
