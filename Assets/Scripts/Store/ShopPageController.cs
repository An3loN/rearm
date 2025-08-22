using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopPageController : MonoBehaviour
{
    public static ShopPageController Instance;

    private List<ShopWeaponView> shopWeaponViews = new List<ShopWeaponView>();
    private List<GunController> boughtGunControllers = new List<GunController>();
    private List<GunController> activeGunControllers = new List<GunController>();
    [SerializeField] private List<Transform> tierLineTransforms;
    [SerializeField] private GameObject weaponViewObject;
    
    private void Start()
    {
        Instance = this;
    }

    public void Init()
    {
    }

    void DrawGuns()
    {
        List<int> tierCounter = new List<int>() {
            0,
            0,
            0,
            0
        };
        shopWeaponViews.Clear();
        foreach (var gunController in StoreController.Instance.allGunControllers)
        {
            DrawOneGun(gunController,tierCounter[gunController.tier]);
            tierCounter[gunController.tier]++;
        }
    }

    void DrawOneGun(GunController gunController, int position)
    {
        ShopWeaponView weaponView =
            Instantiate(weaponViewObject, tierLineTransforms[gunController.tier]).GetComponent<ShopWeaponView>();
        weaponView.Init(gunController);
        weaponView.rectTransform.anchoredPosition = new Vector3(48 + 96 * position, 0, 0);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        DrawGuns();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}