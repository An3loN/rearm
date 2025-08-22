using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

public class EnemyController : MonoBehaviour
{
    Rigidbody2D rb;
    WallChecker wallChecker;
    GroundChecker groundChecker;
    [NonSerialized] public Transform spawnPointTransform;
    [SerializeField] private SpriteRenderer whiteSpriteRenderer;
    [SerializeField] float speed = 1f;
    [SerializeField] private int hp = 1;
    private int startHp;
    private bool dead = false;
    private SpriteMask spriteMask;
    private Animator animator;
    private new Collider2D collider;
    float speedModifier = 1;
    int dir = 1;
    public enum Direction
    {
        left = 1,
        right
    }
    public Direction direction = Direction.left;
    SpriteRenderer spriteRenderer;
    private static readonly int DamageRecieve = Animator.StringToHash("damageRecieve");
    
    public void Init(Transform _spawnPointTransform)
    {
        startHp = hp;
        collider = gameObject.GetComponent<Collider2D>();
        animator = gameObject.GetComponent<Animator>();
        spawnPointTransform = _spawnPointTransform;
        rb = gameObject.GetComponent<Rigidbody2D>();
        wallChecker = gameObject.GetComponent<WallChecker>();
        Physics2D.IgnoreLayerCollision(9, 9);
        groundChecker = gameObject.GetComponent<GroundChecker>();
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        Spawn();        
    }
    void Spawn()
    { 
        if (direction == Direction.left)
        {
            dir = -1;
        }
        else
        {
            dir = 1;
        }
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * dir, transform.localScale.y, 1f);
        transform.position = spawnPointTransform.position;
        rb.velocity = new Vector2(speedModifier * speed * dir, 0);
        hp = startHp;
    }
    
    void Update()
    {
        if (wallChecker.isWall)
        {
            transform.localScale = new Vector3(transform.localScale.x * -1f, transform.localScale.y, 1f);
            dir *= -1;
        }
        if(!dead) rb.velocity = new Vector2(speedModifier * speed * dir, rb.velocity.y);
        if(whiteSpriteRenderer.enabled) whiteSpriteRenderer.sprite = spriteRenderer.sprite;
    }

    public void RecieveDamage()
    {
        RecieveDamage(1);
    }
    public void RecieveDamage(int damage)
    {
        hp = hp - damage;
        StartCoroutine(nameof(OnRecieveDamageCoroutine));
        if (hp < 1)
        {
            dead = true;
            StartCoroutine(nameof(Death));
            this.enabled = false;
            collider.enabled = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Fire"))
        {
            Respawn();
        }
        /*if (collision.gameObject.CompareTag("Toxic"))
        {
            RecieveDamage(5);
        }*/
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Toxic"))
        {
            RecieveDamage(5);
        }
    }

    private void Respawn()
    {
        GetAngry();
        Spawn();
    }
    void GetAngry()
    {
        speedModifier = 1.7f;
        spriteRenderer.color = new Color(1, 0.2f, 0.2f);
    }
    IEnumerator OnRecieveDamageCoroutine()
    {
        whiteSpriteRenderer.enabled = true;
        yield return new WaitForSeconds(0.05f);
        whiteSpriteRenderer.enabled = false;
    }

    IEnumerator Death()
    {
        float deathTime = 0.1f;
        float timePassed = 0f;
        while (timePassed < deathTime)
        {
            rb.velocity = Vector2.up * 2f;
            timePassed += Time.fixedDeltaTime;
            Color color = spriteRenderer.color;
            spriteRenderer.color = new Color(color.r,color.g,color.b,1 - timePassed/deathTime);
            yield return new WaitForFixedUpdate();
        }
        EnemyDestroy();
    }
    public void EnemyDestroy()
    {
        LevelController.Instance.enemies.Remove(gameObject);
        Destroy(gameObject);
    }
}
