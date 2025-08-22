using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

public class BulletScript : MonoBehaviour
{
    [SerializeField] public float bulletSpeed = 10f;
    [SerializeField] public byte throughHits = 0;
    [SerializeField] public int damage = 1;
    [SerializeField] bool afterDeathKill = false;
    [SerializeField] public bool autoAim = false;
    [SerializeField] private float aimSpeed = 100f;
    private int groundMask = 1 << 8;
    float speed;
    BoxCollider2D col;
    [NonSerialized] public float playersScale;
    [NonSerialized] public Rigidbody2D rb;
    [NonSerialized] public Animator anim;
    [NonSerialized] public bool hit = false;
    private bool aimCoroutineStarted = false;
    private Transform nearestEnemyTransform = new RectTransform();
    private static readonly int BulletDeath = Animator.StringToHash("BulletDeath");

    public void Init()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        anim = gameObject.GetComponent<Animator>();
        col = gameObject.GetComponent<BoxCollider2D>();
        speed = bulletSpeed;
        transform.localScale = new Vector3(1, 1, 1);
    }
    
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (autoAim)
        {
            if (!aimCoroutineStarted)
            {
                StartCoroutine(nameof(AimCoroutine));
                aimCoroutineStarted = true;
            }

            if (nearestEnemyTransform != null)
                rb.velocity = Vector2.Lerp(rb.velocity.normalized,
                    (nearestEnemyTransform.position - transform.position).normalized,
                    aimSpeed * Time.fixedDeltaTime).normalized * speed;
            else if (rb.velocity == Vector2.zero)
                rb.velocity = Vector2.right * (playersScale * speed);
            else
            {
                Vector2 leftSideVector = new Vector2(-rb.velocity.y, rb.velocity.x) * 0.3f + rb.velocity;
                Vector2 rightSideVector = new Vector2(rb.velocity.y, -rb.velocity.x) * 0.3f + rb.velocity;
                Debug.DrawRay(transform.position, leftSideVector, Color.yellow, 0.05f);
                Debug.DrawRay(transform.position, rightSideVector, Color.yellow, 0.05f);
                Debug.DrawRay(transform.position, rb.velocity.normalized * 5f, Color.yellow, 0.05f);
                var leftHit = Physics2D.Raycast(transform.position,
                    leftSideVector, 999f, groundMask);
                var rightHit = Physics2D.Raycast(transform.position,
                    rightSideVector, 999f, groundMask);
                var closeLeftHit = Physics2D.Raycast(transform.position,
                    leftSideVector, 1f, groundMask);
                var closeRightHit = Physics2D.Raycast(transform.position,
                    rightSideVector, 1f, groundMask);
                if (Physics2D.Raycast(transform.position, rb.velocity, 5f, groundMask) || closeRightHit || closeLeftHit)
                {
                    if (Math.Abs(leftHit.distance - rightHit.distance) < 0.1f)
                    {
                        if (Random.Range(0, 1) == 0)
                        {
                            rb.velocity = Vector2.Lerp(rb.velocity, leftSideVector, aimSpeed * Time.fixedDeltaTime)
                                .normalized * speed;
                        }
                        else
                        {
                            rb.velocity = Vector2.Lerp(rb.velocity, rightSideVector, aimSpeed * Time.fixedDeltaTime)
                                .normalized * speed;
                        }

                    }
                    else if (leftHit.distance > 5f || rightHit.distance > 5f)
                    {
                        if (leftHit.distance > rightHit.distance)
                        {
                            rb.velocity = Vector2.Lerp(rb.velocity, leftSideVector, aimSpeed * Time.fixedDeltaTime)
                                .normalized * speed;
                        }
                        else
                        {
                            rb.velocity = Vector2.Lerp(rb.velocity, rightSideVector, aimSpeed * Time.fixedDeltaTime)
                                .normalized * speed;
                        }
                    }
                    else
                    {
                        Vector2 rightPerpendicular = new Vector2(rb.velocity.y, -rb.velocity.x) + rb.velocity;
                        Vector2 leftPerpendicular = new Vector2(-rb.velocity.y, rb.velocity.x) + rb.velocity;
                        RaycastHit2D leftPerpendicularHit = Physics2D.Raycast(transform.position,
                            leftPerpendicular, 999f, groundMask);
                        RaycastHit2D rightPerpendicularHit = Physics2D.Raycast(transform.position,
                            rightPerpendicular, 999f, groundMask);
                        if (leftPerpendicularHit.distance > rightPerpendicularHit.distance)
                        {
                            rb.velocity = Vector2.Lerp(rb.velocity, leftSideVector, aimSpeed * Time.fixedDeltaTime)
                                .normalized * speed;
                        }
                        else
                        {
                            rb.velocity = Vector2.Lerp(rb.velocity, rightSideVector, aimSpeed * Time.fixedDeltaTime)
                                .normalized * speed;
                        }
                    }
                    
                }
            }
        }
        else
            rb.velocity = new Vector2(speed * playersScale, 0);
        if (rb.velocity.y > 0)
        {
            rb.rotation = Vector2.Angle(rb.velocity, Vector2.right);
        }
        else
        {
            rb.rotation = -1*Vector2.Angle(rb.velocity, Vector2.right);
        }
        
        Debug.DrawRay(transform.position, rb.velocity.normalized * 5f, Color.red, 0.05f);
    }
    public void BulletDestroy()
    {
        Destroy(gameObject);
    }
    void StartDestroying()
    {
        col.enabled = false;
        anim.SetTrigger(BulletDeath);
        rb.velocity = Vector2.zero;
        speed = 0;
        hit = true;
        this.enabled = false;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && !hit)
        {
            StartDestroying();
        }
        else if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("Bullet") && !hit)
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                collision.gameObject.GetComponent<EnemyController>().RecieveDamage(damage);
            }
            if (throughHits > 0)
            {
                throughHits--;
            }
            else
            {
                StartDestroying();
            }
        }
        else if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("Bullet") && hit && afterDeathKill)
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                collision.gameObject.GetComponent<EnemyController>().RecieveDamage(damage);
            }
        }
    }

    IEnumerator AimCoroutine()
    {
        while (autoAim)
        {
            if (LevelController.Instance.enemies.Count > 0)
            {
                Transform _nearestEnemyTransform = new RectTransform();
                float nearestDistance = 9999999f;
                foreach (var enemy in LevelController.Instance.enemies)
                {
                    float Distance = (enemy.transform.position - transform.position).magnitude;
                    Debug.DrawRay(transform.position,enemy.transform.position - transform.position, Color.green, 0.1f);
                    if (nearestDistance > Distance && !Physics2D.Raycast(transform.position,enemy.transform.position - transform.position, Distance, groundMask))
                    {
                        nearestDistance = Distance;
                        _nearestEnemyTransform = enemy.transform;
                    }
                }
                nearestEnemyTransform = _nearestEnemyTransform;
            }
            yield return new WaitForSeconds(0.1f);
        }
    }
}
