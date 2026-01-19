using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {
    [SerializeField] private Player enemy;
    [SerializeField] public int playerID;
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;
    [SerializeField] private CapsuleCollider2D standHitbox;
    [SerializeField] private CapsuleCollider2D crouchHitbox;
    [SerializeField] private BoxCollider2D lPunchHitbox;
    [SerializeField] private BoxCollider2D rPunchHitbox;
    [SerializeField] private LayerMask whatIsEnemy;

    public bool isFacingRight;
    public bool isMakingAnAbility;
    public bool isGrounded;
    public bool isCrouched;
    public bool isStunned;
    public bool canMoveRight = true;
    public bool canMoveLeft = true;
    private bool isEnemyAI;

    private Player player;
    private Character character;
    private Animator animator;
    private float horInput;
    private KeyScheme keyScheme;

    private void Awake() {
        player = GetComponent<Player>();
        character = GetComponent<Character>();
        animator = GetComponent<Animator>();
    }

    private void Start() {
        //Player1 starts on the left (facing right)
        //Player2 starts on the right (facing left)
        if (playerID == 1) {
            isFacingRight = true;
        }
        else {
            isFacingRight = false;
        }
        keyScheme = new KeyScheme(playerID);
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Pause)) {
            GameManager.Instance.PauseGame();
        }
        if (!isMakingAnAbility && !isStunned) {
            if (!isEnemyAI) {
                horInput = Input.GetAxisRaw(keyScheme.movementAxis);

                if (Input.GetKeyDown(keyScheme.jump) && isGrounded) {
                    if(isCrouched) { GetUp(); }
                    GetComponent<Rigidbody2D>().AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
                }
                if (Input.GetKeyDown(keyScheme.crouch) && isGrounded && !isCrouched) {
                    Crouch();
                }
                if (!Input.GetKey(keyScheme.crouch) && isCrouched) {
                    GetUp();
                }
                if (Input.GetKeyDown(keyScheme.punch) && !isCrouched) {
                    Punch();
                }
                if (Input.GetKeyDown(keyScheme.ability) && !isCrouched) {
                    if (character.BasicAbility()) {
                        //Give player 10 more ultimate points if he hits the ability
                        player.AddUltimateBarEnegy(10);
                    }
                }
                if (Input.GetKeyDown(keyScheme.ability) && isCrouched) {
                    if (character.AbilityDown()) {
                        //Give player 10 more ultimate points if he hits the ability
                        player.AddUltimateBarEnegy(10);
                    }
                }
                if (Input.GetKeyDown(keyScheme.ultimate) && !isCrouched && player.IsUltimateReady()) {
                    character.UltimateAbility();
                }
            }
            else {
                horInput = GetComponent<EnemyAI>().horInput;
                if (GetComponent<EnemyAI>().punch) {
                    Punch();
                    GetComponent<EnemyAI>().Cooldown();
                }
                if (GetComponent<EnemyAI>().ability) {
                    if (character.BasicAbility()) {
                        //Give player 10 more ultimate points if he hits the ability
                        player.AddUltimateBarEnegy(10);
                    }
                    GetComponent<EnemyAI>().Cooldown();
                }
                if (GetComponent<EnemyAI>().ult) {
                    character.UltimateAbility();
                    GetComponent<EnemyAI>().Cooldown();
                }
            }
        }

        //Prevent player from moving outside the screen
        if ((horInput < 0 && !canMoveLeft) || (horInput > 0 && !canMoveRight) || isMakingAnAbility) {
            horInput = 0;
        }

        //Flip player to the right direction
        if (transform.position.x < enemy.transform.position.x) {
            isFacingRight = true;
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else {
            isFacingRight = false;
            GetComponent<SpriteRenderer>().flipX = true;
        }
    }

    //Move!
    private void LateUpdate() {
        transform.Translate(horInput * Time.deltaTime * speed, 0, 0);
    }

    private void Crouch() {
        isCrouched = true;
        animator.SetBool("IsCrouching", true);
        standHitbox.enabled = false;
        crouchHitbox.enabled = true;
    }

    private void GetUp() {
        isCrouched = false;
        animator.SetBool("IsCrouching", false);
        standHitbox.enabled = true;
        crouchHitbox.enabled = false;
    }

    //Player is not on the edge of the screen anymore, so he can now move Freely
    public void FreeMove() {
        canMoveLeft = true;
        canMoveRight = true;
    }

    private void Punch() {
        //If energy is enough you can punch
        if (!GetComponent<Player>().UseEnergy(500)) {
            return;
        }
        //Block player from doing anything else
        isMakingAnAbility = true;

        //Play Animation
        StartAnimation("IsPunching", .2f);

        //Play SFX
        GameManager.Instance.PlayPunchSFX(player.name);

        //Trigger the hitbox
        if (Ability(lPunchHitbox, rPunchHitbox)) {
            enemy.TakeDamage(75);
            player.AddUltimateBarEnegy(5);
        }
    }

    public bool Ability(BoxCollider2D lHitbox, BoxCollider2D rHitbox) {
        //Trigger right hitbox or left hitbox
        if (isFacingRight) {
            if (rHitbox.IsTouchingLayers(whatIsEnemy)) {
                return true;
            }
        }
        else {
            if (lHitbox.IsTouchingLayers(whatIsEnemy)) {
                return true;
            }
        }
        return false;
    }

    public void Initialize(int playerID, Player enemy, LayerMask whatIsEnemy, bool isEnemyAI = false) {
        this.playerID = playerID;
        this.enemy = enemy;
        transform.Find("Stand Hitbox").gameObject.layer = 5 + playerID; //Layer 6 is Player1, Layer 7 is Player2
        transform.Find("Crouch Hitbox").gameObject.layer = 5 + playerID; //Layer 6 is Player1, Layer 7 is Player2
        this.whatIsEnemy = whatIsEnemy;
        this.isEnemyAI = isEnemyAI;
    }

    public void Stun(float time) {
        isStunned = true;
        GetComponent<SpriteRenderer>().color = Color.magenta;
        StartCoroutine(Unstun(time));
    }

    private IEnumerator Unstun(float time) {
        yield return new WaitForSeconds(time);
        isStunned = false;
        GetComponent<SpriteRenderer>().color = Color.white;
    }

    public Player GetEnemy() {
        return enemy;
    }

    public void StartAnimation(string name, float duration) {
        animator.SetBool(name, true);
        StartCoroutine(StopAnimation(name, duration));
    }

    private IEnumerator StopAnimation(string name, float duration) {
        yield return new WaitForSecondsRealtime(duration);

        //Unlock the player so he can do it whatever he wants
        isMakingAnAbility = false;

        //Stop any animation from playing
        animator.SetBool(name, false);
    }
}

public class KeyScheme {
    public string movementAxis;
    public KeyCode jump;
    public KeyCode crouch;
    public KeyCode punch;
    public KeyCode ability;
    public KeyCode ultimate;

    public KeyScheme(int playerID) {
        if (playerID == 1) {
            movementAxis = PlayerPrefs.GetString("movementAxis1", "Horizontal1");
            jump = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("jump1", "W"));
            crouch = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("crouch1", "S"));
            punch = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("punch1", "B"));
            ability = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ability1", "N"));
            ultimate = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ultimate1", "M"));
        }
        else if (playerID == 2) {
            movementAxis = PlayerPrefs.GetString("movementAxis2", "Horizontal2");
            jump = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("jump2", "UpArrow"));
            crouch = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("crouch2", "DownArrow"));
            punch = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("punch2", "Keypad1"));
            ability = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ability2", "Keypad2"));
            ultimate = (KeyCode)System.Enum.Parse(typeof(KeyCode), PlayerPrefs.GetString("ultimate2", "Keypad3"));
        }
        else {
            Debug.LogError("WRONG PLAYER ID ON KeyScheme");
        }
    }
}
