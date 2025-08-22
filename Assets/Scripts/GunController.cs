using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunController : MonoBehaviour
{
    [SerializeField] public string gunName = "a gun";
    [SerializeField] public int gunID;
    [SerializeField] public Sprite centeredSprite;
    [SerializeField] public string family = "a family";
    [SerializeField] protected GameObject bullet;
    [SerializeField] protected Transform bulletPoint;
    [SerializeField] protected float knockBackForce = 0;
    [SerializeField] public int tier = 1;
    [SerializeField] protected string fireAnimationTriggerName;
    protected Animator animator;
    protected BulletScript bulletScript;
    [NonSerialized] public Transform playerTransform;
    [SerializeField] protected int damage = 1;
    [SerializeField] protected float shootInterval = 0.5f;
    [SerializeField] protected float bulletSpeed = 0.38f;
    [SerializeField] protected bool hasAutoAim = false;
    [SerializeField] protected byte throughHits = 0;

    void Awake()
    {
        if (fireAnimationTriggerName != null)
        {
            animator = gameObject.GetComponent<Animator>();
        }
    }
    /*protected virtual void SpawnBullet()
    {
        KnockBack(knockBackForce);
        bulletScript = Instantiate(bullet, new Vector3(bulletPoint.position.x, bulletPoint.position.y, bulletPoint.position.z), Quaternion.identity).GetComponent<BulletScript>();
        bulletScript.gameObject.transform.localScale = new Vector3(playerTransform.localScale.x, 1f, 1f);
        bulletScript.playersScale = playerTransform.localScale.x;
        bulletScript.Init();
    }*/
    protected void SpawnBullet()
    {
        KnockBack(knockBackForce);
        bulletScript = Instantiate(bullet, new Vector3(bulletPoint.position.x, bulletPoint.position.y, bulletPoint.position.z), Quaternion.identity).GetComponent<BulletScript>();
        bulletScript.gameObject.transform.localScale = new Vector3(playerTransform.localScale.x, 1f, 1f);
        bulletScript.playersScale = playerTransform.localScale.x;
        bulletScript.bulletSpeed = bulletSpeed;
        bulletScript.damage = damage;
        bulletScript.throughHits = throughHits;
        bulletScript.autoAim = hasAutoAim;
        bulletScript.Init();
    }

    public void KnockBack(float force)
    {
        ChevikController.Instance.rb.AddForce(new Vector2(-3*playerTransform.localScale.x,1).normalized * force);
    }
    public virtual void OnUpdate()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            SpawnBullet();
        }
    }

    void Update()
    {
        OnUpdate();
    }
    
}
