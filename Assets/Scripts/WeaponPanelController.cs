using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class WeaponPanelController : MonoBehaviour
{
    public static WeaponPanelController Instance;
    
    [SerializeField] GameController gameController;
    [SerializeField] private GameObject weaponViewObject;
    [SerializeField] private GameObject cursorObject;
    [SerializeField] private Image preferedWeaponViewImage;
    [SerializeField] private GameObject propertyPanelObject;
    private List<GameObject> gunViews = new List<GameObject>();
    private int cursorPosition;
    private Transform cursorTransform;
    Vector2 panelSize = new Vector2(980f, 196f);
    private Image panelImage;
    private RectTransform rectTransform;
    private GameObject preferedWeapon;
    private PropertyViewerController propertyViewerController;
    
    private void Awake()
    {
        if (panelImage == null) panelImage = gameObject.GetComponent<Image>();
        rectTransform = gameObject.GetComponent<RectTransform>();
        cursorTransform = cursorObject.GetComponent<Transform>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            cursorPosition++;
            if (cursorPosition >= gameController.activeGunCount)
            {
                cursorPosition = 0;
            }
            SetCursorPosition(cursorPosition);
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            cursorPosition--;
            if (cursorPosition < 0)
            {
                cursorPosition = gameController.activeGunCount - 1;
            }
            SetCursorPosition(cursorPosition);
        }
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.X))
        {
            RepickWeapon();
        }
    }

    public void RepickWeapon()
    {
        if (cursorPosition < gameController.activeGunPool.Count)
        {
            gameController.activeGunPool[cursorPosition] = preferedWeapon;
        }
        else
        {
            gameController.activeGunPool.Add(preferedWeapon);
        }
        foreach (var gunView in gunViews)
        {
            Destroy(gunView);
        }
        ChevikController.controllable = true;
        cursorObject.SetActive(false);
        EquipmentPanelController.Instance.SetEquipment(gameController.activeGunPool);
        gameObject.SetActive(false);
    }

    private void WeaponMenuPopUp(float pt)
    {
        rectTransform.sizeDelta = panelSize * pt;
        rectTransform.localPosition = new Vector3(0, pt * 80f, 0);
        panelImage.color = new Color(1, 1, 1, pt / 0.8f);
    }
    
    public void ShowWeaponMenu(GameObject _preferedWeapon)
    {
        panelSize = new Vector2(196f * gameController.activeGunCount, 196f);
        ChevikController.controllable = false;
        preferedWeapon = _preferedWeapon;
        gameObject.SetActive(true);
        Tween weaponMenyPopUpTween = DOTween.To(WeaponMenuPopUp, 0, 1, 0.5f);
        weaponMenyPopUpTween.onComplete = OnMenuShown;
        //DOTween.To(WeaponMenuPopUp, 0, 1,0.5f).onComplete = OnMenuShown;
    }

    void OnMenuShown()
    {
        /*int counter = 0;
        foreach (var gunObject in gameController.activeGunPool)
        {
            
            Sprite gunSprite = gunObject.GetComponent<GunController>().centeredSprite;
            GameObject viewObject = Instantiate(weaponViewObject, transform);
            viewObject.transform.localPosition = new Vector3(-1*panelSize.x/2f + 98f + counter*196,0f,0f);
            viewObject.GetComponent<Image>().sprite = gunSprite;
            gunViews.Add(viewObject);
            counter++;
        }*/

        for (int counter = 0; counter < GameController.Instance.activeGunCount; counter++)
        {
            GameObject viewObject = Instantiate(weaponViewObject, transform);
            viewObject.transform.localPosition = new Vector3(-1*panelSize.x/2f + 98f + counter*196,0f,0f);
            if (counter < gameController.activeGunPool.Count)
            {
                GameObject gunObject = gameController.activeGunPool[counter];
                Sprite gunSprite = gunObject.GetComponent<GunController>().centeredSprite;
                viewObject.GetComponent<Image>().sprite = gunSprite;
            }
            gunViews.Add(viewObject);
        }
        cursorObject.SetActive(true);
        preferedWeaponViewImage.sprite = preferedWeapon.GetComponent<GunController>().centeredSprite;
        cursorPosition = 0;
        Vector3 lastCursorPosition = cursorTransform.localPosition;
        cursorTransform.localPosition =
            new Vector3(-1*panelSize.x/2f + 98f + cursorPosition * 196, lastCursorPosition.y, lastCursorPosition.z);
    }

    void SetInfo()
    {
        if(propertyViewerController!=null) Destroy(propertyViewerController.gameObject);
        propertyViewerController = Instantiate(propertyPanelObject, cursorTransform).GetComponent<PropertyViewerController>();
        propertyViewerController.transform.localPosition += Vector3.up * 200;
        GunController gunController = gameController.activeGunPool[cursorPosition].GetComponent<GunController>();
        //propertyViewerController.Init(gunController.gunName, gunController.gunData.upgrageLevel, gunController.tier, gunController.centeredSprite, gunController.GetUpgradeInfo(gunController.gunData.upgrageLevel));
    }
    public void SetCursorPosition(int _cursorPosition)
    {
        cursorPosition = _cursorPosition;
        Vector3 lastCursorPosition = cursorTransform.localPosition;
        cursorTransform.localPosition =
            new Vector3(-1*panelSize.x/2f + 98f + cursorPosition * 196, lastCursorPosition.y, lastCursorPosition.z);
        SetInfo();
    }

    public void SetCursorPositionByTransform(Transform _transform)
    {
        for (int i = 0; i < gunViews.Count; i++)
        {
            if (gunViews[i].transform.position == _transform.position)
            {
                SetCursorPosition(i);
                return;
            }
        }
    }
}
