using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrewarmGun : GunController
{
    float warmTime;
    [SerializeField] private SpriteRenderer emissionSpriteRenderer;
    [SerializeField] private GameObject particlesGameObject;
    private bool shotIsWarmed;

    void Awake()
    {
        particlesGameObject.SetActive(false);
        emissionSpriteRenderer.color = new Color(1, 1, 1, 1);
    }
    public override void OnUpdate()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            StartCoroutine(nameof(WarmShot));
        }
        if (Input.GetKeyUp(KeyCode.X))
        {
            StopCoroutine(nameof(WarmShot));
            emissionSpriteRenderer.color = new Color(1,1,1, 1);
            particlesGameObject.SetActive(false);
            if (shotIsWarmed)
            {
                SpawnBullet();
            }
            shotIsWarmed = false;
        }
    }
    /*protected override void SpawnBullet()
    {
        KnockBack(knockBackForce);
        bulletScript = Instantiate(bullet, new Vector3(bulletPoint.position.x, bulletPoint.position.y, bulletPoint.position.z), Quaternion.identity).GetComponent<BulletScript>();
        bulletScript.gameObject.transform.localScale = new Vector3(playerTransform.localScale.x, 1f, 1f);
        bulletScript.playersScale = playerTransform.localScale.x;
        bulletScript.bulletSpeed = bulletSpeed;
        bulletScript.damage = damage;
        bulletScript.autoAim = hasAutoAim;
        bulletScript.throughHits = throughHits;
        bulletScript.Init();
    }*/
    IEnumerator WarmShot()
    {
        float timePassed = 0;
        while (timePassed < warmTime)
        {
            timePassed += Time.fixedDeltaTime;
            emissionSpriteRenderer.color = new Color(1,1,1, 1 - timePassed/warmTime);
            yield return new WaitForFixedUpdate();
        }
        particlesGameObject.SetActive(true);
        shotIsWarmed = true;
    }
}
