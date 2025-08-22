using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoubleGreen : GunController
{
    [SerializeField] private Transform leftBulletPoint;
    [SerializeField] private float prefireInterval = 0.1f;
    bool isAbleToShoot = true;
    bool prefire = false;
    private bool prefirePossible;
    
    public override void OnUpdate()
    {
        if ((Input.GetKeyDown(KeyCode.X) || prefire) && isAbleToShoot)
        { 
            SpawnBullets();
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
    
    void SpawnBullets()
    {
        bulletScript = Instantiate(bullet, new Vector3(bulletPoint.position.x, bulletPoint.position.y, bulletPoint.position.z), Quaternion.identity).GetComponent<BulletScript>();
        bulletScript.gameObject.transform.localScale = new Vector3(playerTransform.localScale.x, 1f, 1f);
        bulletScript.playersScale = playerTransform.localScale.x;
        bulletScript.bulletSpeed = bulletSpeed;
        bulletScript.damage = damage;
        bulletScript.autoAim = hasAutoAim;
        bulletScript.Init();
        bulletScript = Instantiate(bullet, new Vector3(leftBulletPoint.position.x, leftBulletPoint.position.y, leftBulletPoint.position.z), Quaternion.identity).GetComponent<BulletScript>();
        bulletScript.gameObject.transform.localScale = new Vector3(playerTransform.localScale.x * -1, 1f, 1f);
        bulletScript.playersScale = playerTransform.localScale.x * -1;
        bulletScript.bulletSpeed = bulletSpeed;
        bulletScript.damage = damage;
        bulletScript.autoAim = hasAutoAim;
        bulletScript.Init();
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
