using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ToxicGround : MonoBehaviour
{
    private int groundMask = 1 << 8;
    private int toxicMask = 1 << 7;
    private RaycastHit2D hit;
    private bool leftIsWall, leftIsToxic, leftIsNoGround, rightIsWall, rightIsToxic, rightIsNoGround;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private BoxCollider2D toxicCollider;
    [SerializeField] float spreadRadius = 1.6f;

    public float Width
    {
        get
        {
            return toxicCollider.size.x;
        }
        set
        {
            toxicCollider.size = new Vector2(value, toxicCollider.size.y);
            spriteRenderer.size = new Vector2(value, spriteRenderer.size.y);
        }
    }

    void Awake()
    {
        Vector3 position = transform.position;
        #region WallChecking
        float distanceToLeftWall = 1000f;
        var hit = Physics2D.Raycast(new Vector2(position.x, position.y) + Vector2.up * 0.2f, Vector2.left, spreadRadius, groundMask);
        if (hit)
        {
            leftIsWall = true;
            distanceToLeftWall = hit.distance;
        }
        else leftIsWall = false;
        
        float distanceToRightWall = 1000f;
        hit = Physics2D.Raycast(new Vector2(position.x, position.y) + Vector2.up * 0.2f, Vector2.right, spreadRadius, groundMask);
        if (hit)
        {
            rightIsWall = true;
            distanceToRightWall = hit.distance;
        }
        else rightIsWall = false;
        #endregion
        
        List<RaycastHit2D> hits = new List<RaycastHit2D>();
        if (leftIsWall)
        {
            hits.AddRange(Physics2D.RaycastAll(new Vector2(position.x, position.y) + Vector2.up * 0.2f, Vector2.left, distanceToLeftWall, toxicMask));
        }
        else
        {
            hits.AddRange(Physics2D.RaycastAll(new Vector2(position.x, position.y) + Vector2.up * 0.2f, Vector2.left, spreadRadius, toxicMask));
        }

        if (rightIsWall)
        {
            hits.AddRange(Physics2D.RaycastAll(new Vector2(position.x, position.y) + Vector2.up * 0.2f, Vector2.right, distanceToRightWall, toxicMask));
        }
        else
        {
            hits.AddRange(Physics2D.RaycastAll(new Vector2(position.x, position.y) + Vector2.up * 0.2f, Vector2.right, spreadRadius, toxicMask));
        }

        if (hits != null)
        {
            float mostRightToxicX = -9999f;
            float mostLeftToxicX = 9999f;
            ToxicGround mostLeftToxic = null;
            ToxicGround mostRightToxic = null;
            foreach (var _hit in hits)
            {
                ToxicGround toxic = _hit.transform.gameObject.GetComponent<ToxicGround>();
                float width = toxic.Width;
                if (_hit.transform.position.x + width/2f > mostRightToxicX)
                {
                    mostRightToxicX = _hit.transform.position.x + width/2;
                    mostRightToxic = toxic;
                }

                if (_hit.transform.position.x - width/2f < mostLeftToxicX)
                {
                    mostLeftToxicX = _hit.transform.position.x - width/2;
                    mostLeftToxic = toxic;
                }
                if(toxic != this) Destroy(toxic.gameObject);
            }
            transform.position = new Vector3((mostLeftToxicX + mostRightToxicX) / 2f,
                mostLeftToxic.transform.position.y, transform.position.z);
            Width = mostRightToxicX - mostLeftToxicX;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
