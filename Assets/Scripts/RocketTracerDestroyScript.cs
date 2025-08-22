using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketTracerDestroyScript : MonoBehaviour
{
    [SerializeField] Animator tracerAnim;
    private BulletScript bulletScript;

    private void Awake()
    {
        bulletScript = gameObject.GetComponent<BulletScript>();
    }

    // Start is called before the first frame update
    private void Update()
    {
        if (bulletScript.hit)
        {
            OnHit();
        }
    }

    void OnHit()
    {
        tracerAnim.SetBool("isStarting", false);
        tracerAnim.SetFloat("animSpeed", -1);
        CinemachineCameraShake.Instance.ShakeCamera(5,0.3f);
        this.enabled = false;
    }
}
