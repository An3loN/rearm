using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class ToxicGreen : GunController
{
    [SerializeField] private GameObject ToxicGroundObject;
    private int groundMask = 1 << 8;
    private bool stopCoroutineTrigger = false;
    public override void OnUpdate()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            stopCoroutineTrigger = false;
            StartCoroutine(nameof(ShootCoroutine));
        }

        if (Input.GetKeyUp(KeyCode.X))
        {
            stopCoroutineTrigger = true;
        }
    }

    IEnumerator ShootCoroutine()
    {
        while (!stopCoroutineTrigger)
        {
            RaycastHit2D hit = Physics2D.Raycast(bulletPoint.position, new Vector2(3 * playerTransform.localScale.x, -1), 5f, groundMask);
            if (hit && !Physics2D.Raycast(hit.point + Vector2.up*0.2f + Vector2.left * 0.1f, Vector2.right, 0.2f, groundMask))
            {
                Instantiate(ToxicGroundObject, new Vector3(hit.point.x, hit.point.y,0), quaternion.identity);
            }
            yield return new WaitForSeconds(shootInterval);
        }
        stopCoroutineTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            other.gameObject.GetComponent<EnemyController>().RecieveDamage(5);
        }
    }
}
