using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallChecker : MonoBehaviour
{
    public bool isWall;
    int layerMask = 1 << 8;
    [SerializeField] float height = 0;
    [SerializeField] Transform originTransform;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        isWall = Physics2D.Raycast(new Vector2(originTransform.position.x, originTransform.position.y), Vector2.up, height, layerMask);
        Debug.DrawRay(new Vector2(originTransform.position.x, originTransform.position.y), Vector2.up * height, Color.green, 0.2f);
    }
}
