using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    bool isGrounded;
    public bool isAbleToJump;
    int layerMask = 1 << 8;
    [SerializeField] float averageWidth = 0;
    [SerializeField] float height = 1.7f;
    [SerializeField] float widthOffset = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x * widthOffset - averageWidth, transform.position.y - height), Vector2.right, 1f, layerMask);
        if (isGrounded == true && isAbleToJump == false)
        {
            isAbleToJump = true;
        }
        else if (isGrounded == false & isAbleToJump == true)
        {
            StartCoroutine(AbilityToJumpDelay());
        }
    }

    IEnumerator AbilityToJumpDelay()
    {
        yield return new WaitForSeconds(0.1f);
        isAbleToJump = false;
    }
}
