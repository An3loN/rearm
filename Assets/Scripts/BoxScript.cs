using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxScript : MonoBehaviour
{
    Rigidbody2D rb;
    BoxCollider2D col;
    GameController gameController;
    
    // Start is called before the first frame update
    public void Init(GameController _gameController)
    {
        gameController = _gameController;
        rb = gameObject.GetComponent<Rigidbody2D>();
        col = gameObject.GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == 8)
        {
            rb.velocity = new Vector2(0, 0);
            rb.isKinematic = true;
            col.isTrigger = true;
        }

        OnCollide(collision.gameObject.tag);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnCollide(collision.gameObject.tag);
    }

    void ChangeWeapon()
    {
        int rand = Random.Range(0, gameController.activeGunPool.Count - 1); ;
        if (rand >= gameController.currentGunID) rand += 1;
        gameController.currentGunID = rand;
        gameController.CurrentGun = gameController.activeGunPool[rand];

    }

    void OnCollide(string tag)
    {
        if (tag == "Player")
        {
            ChangeWeapon();
            Destroy(gameObject);

            gameController.IncreaseScore();
            //gameController.SpawnBox();
        }
    }

}
