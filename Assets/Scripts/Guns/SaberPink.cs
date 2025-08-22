using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class SaberPink : GunController
{
    [SerializeField] private float size = 1;
    [SerializeField] private float prefireInterval = 0.1f;
    private GameObject damageColliderObject;
    bool isAbleToShoot = true;
    bool prefire = false;
    private bool prefirePossible;

    public override void OnUpdate()
    {
        if ((Input.GetKey(KeyCode.X) || prefire) && isAbleToShoot)
        {
            animator.SetTrigger(fireAnimationTriggerName);
            SpawnDamageCollider();
            SaberPinkDamageZone damageZone = damageColliderObject.GetComponent<SaberPinkDamageZone>();
            damageZone.damage = damage;
            damageZone.transform.localScale = Vector3.one * size;
            isAbleToShoot = false;
            prefire = false;
            StartCoroutine(ShootWaiter());
        }

        if (Input.GetKeyDown(KeyCode.X) && prefirePossible) 
        {
            prefire = true;
            prefirePossible = false;
        }
    }

    void SpawnDamageCollider()
    {
        damageColliderObject = Instantiate(bullet, new Vector3(bulletPoint.position.x, bulletPoint.position.y, bulletPoint.position.z), Quaternion.identity, transform);
    }

    public void DestroyDamageCollider()
    {
        Destroy(damageColliderObject);
    }
    IEnumerator ShootWaiter()
    {
        yield return new WaitForSeconds(shootInterval-prefireInterval);
        prefirePossible = true;
        yield return new WaitForSeconds(prefireInterval);
        prefirePossible = false;
        isAbleToShoot = true;
    }
}
