using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleNonAutoGun : GunController
{
    [SerializeField] private float prefireInterval = 0.1f;
    
    bool isAbleToShoot = true;
    bool prefire = false;
    private bool prefirePossible;
    public override void OnUpdate()
    {
        if ((Input.GetKeyDown(KeyCode.X) || prefire) && isAbleToShoot)
        { 
            SpawnBullet();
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
    
    IEnumerator ShootWaiter()
    {
        yield return new WaitForSeconds(shootInterval-prefireInterval);
        prefirePossible = true;
        yield return new WaitForSeconds(prefireInterval);
        prefirePossible = false;
        isAbleToShoot = true;
    }

}
