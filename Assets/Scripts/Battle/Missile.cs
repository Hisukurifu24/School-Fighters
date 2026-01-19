using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile : MonoBehaviour {
    private bool isDirectionRight;
    private Player target;
    private float damage;
    private float speed;

    private void Update() {
        if (!isDirectionRight) {
            speed *= -1;
            GetComponent<SpriteRenderer>().flipX = true;
            isDirectionRight = true;
        }
        transform.Translate(Vector3.right * speed * Time.deltaTime);

        if(transform.position.x > 100) {
            Destroy(gameObject);
        }
    }

    public void Initialize(int OwnerID, Player enemy, float s, float d) {
        isDirectionRight = OwnerID == 1;
        target = enemy;
        speed = s;
        damage = d;
    }


    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.name == target.name) {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
