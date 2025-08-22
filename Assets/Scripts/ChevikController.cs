using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(GroundChecker))]
public class ChevikController : MonoBehaviour
{
    public static ChevikController Instance;
    public static bool controllable = true;
    [NonSerialized] public Rigidbody2D rb;
    Animator anim;
    GroundChecker groundChecker;
    //[SerializeField] List<Transform> transforms;
    int layerMask = 1 << 8;
    float movement;
    float horizontalVelocity;
    bool facingRight = true;
    bool afterJumpTriggered = false;
    [SerializeField] float speed = 1f;
    [SerializeField] float jumpSpeed = 1f;
    [SerializeField] float maxJumpHoldTime = 0.2f;
    [SerializeField] GameController gameController;
    private bool afterJumpSwitch = false;
    IEnumerator currentCoroutine;
    
    void Start()
    {
        Instance = this;
        rb = gameObject.GetComponent<Rigidbody2D>();
        anim = gameObject.GetComponent<Animator>();
        groundChecker = gameObject.GetComponent<GroundChecker>();
    }

    void Update()
    {
        if (controllable)
        {
            movement = Input.GetAxis("Horizontal");
            if (!gameController.isPaused) Animate();
            Jump();
        }
        else
        {
            movement = 0f;
            Animate();
        }
    }
    
    private void Jump()
    {
        if (Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x * 0.05f - 0.65f, transform.position.y - 1.6f), Vector2.down, 2f, layerMask) ||
            Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - 1.6f), Vector2.down, 2f, layerMask) ||
            Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x * 0.05f + 0.65f, transform.position.y - 1.6f), Vector2.down, 2f, layerMask))
        {
            afterJumpTriggered = true;
        }
        else
        {
            if (afterJumpSwitch)
            {
                StopCoroutine(currentCoroutine);
                afterJumpSwitch = false;
            }

            afterJumpTriggered = false;
        }


        if ((Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.UpArrow)) && groundChecker.isAbleToJump)
        {
            StartCoroutine(JumpVelocityHolder());
        }
        else if ((Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.UpArrow))&& afterJumpTriggered && !groundChecker.isAbleToJump)
        {
            currentCoroutine = AfterJump();
            StartCoroutine(currentCoroutine);
        }


        Debug.DrawRay(new Vector2(transform.position.x, transform.position.y - 1.6f), Vector2.down, Color.red, 2f);
        Debug.DrawRay(new Vector2(transform.position.x - transform.localScale.x * 0.05f - 0.5f, transform.position.y - 1.7f), Vector2.right * 1f, Color.green, 0.2f);
        //Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x * widthOffset - averageWidth, transform.position.y - height), Vector2.right, 1.3f, layerMask)
    }

    IEnumerator AfterJump()
    {
        afterJumpSwitch = true;
        yield return new WaitUntil(() => groundChecker.isAbleToJump);
        StartCoroutine(JumpVelocityHolder());
        afterJumpTriggered = false;
    }

    IEnumerator JumpVelocityHolder()
    {
        float holdingTime = 0f;
        while ((Input.GetKey(KeyCode.Z) || Input.GetKeyDown(KeyCode.UpArrow)) && holdingTime <= maxJumpHoldTime)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
            yield return new WaitForFixedUpdate();
            holdingTime += Time.fixedDeltaTime;

        }
    }

    private void FixedUpdate()
    {
        horizontalVelocity = movement * speed * Time.fixedDeltaTime;
        rb.velocity = new Vector2(horizontalVelocity, rb.velocity.y);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Death();
        }

        if (collision.gameObject.CompareTag("Fire"))
        {
            if (gameController.levelIsFinished)
            {
                gameController.SetNextLevel();
            }
            else
            {
                Death();
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Reward")) return;
        collision.gameObject.GetComponent<RewardController>().playerIsNear = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Reward")) return;
        collision.gameObject.GetComponent<RewardController>().playerIsNear = false;
    }

    void Death()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //delete
        /*
        gameController.activeLevelController.ClearEnemies();
        Destroy(gameController.activeBox);
        gameController.SetNextLevel();*/
        //
    }

    void Animate()
    {
        if (movement > 0 && !facingRight)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
            facingRight = true;
        }
        else if (movement < 0 && facingRight)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
            facingRight = false;
        }
        if (movement != 0)
        {
            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }
        if (groundChecker.isAbleToJump)
        {
            anim.SetBool("isJumping", false);
        }
        else
        {
            anim.SetBool("isJumping", true);
        }
    }

}
