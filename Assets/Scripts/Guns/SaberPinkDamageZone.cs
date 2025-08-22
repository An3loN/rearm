using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaberPinkDamageZone : MonoBehaviour
{
    [NonSerialized] public int damage = 5;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("Bullet"))
        {
            if (collision.gameObject.CompareTag("Enemy"))
            {
                collision.gameObject.GetComponent<EnemyController>().RecieveDamage(damage);
            }
        }
    }
}
