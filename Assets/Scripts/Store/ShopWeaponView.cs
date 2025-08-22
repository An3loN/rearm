using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.UI;

public class ShopWeaponView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image gunImageRenderer;
    [SerializeField] private Image frameImageRenderer;
    [SerializeField] public RectTransform rectTransform;
    [SerializeField] private GameObject propertyPanelObject;
    [NonSerialized] public GunController gunController;
    private Vector2 lastCursorPosition;
    private PropertyViewerController propertyViewerController;
    public void Init(GunController gunController)
    {
        this.gunController = gunController;
        gunImageRenderer.sprite = this.gunController.centeredSprite;
        Highlight();
    }

    void Highlight()
    {
        if (gunController.tier > StoreController.Instance.maxLevelReached)
        {
            gunImageRenderer.color = Color.gray;
            frameImageRenderer.color = Color.gray;
        }
    }
    private void OnDisable()
    {
        Destroy(gameObject);
    }

    void ShowInfo()
    {
        propertyViewerController = Instantiate(propertyPanelObject, lastCursorPosition, quaternion.identity, StoreController.Instance.highPriorityCanvasTransform).GetComponent<PropertyViewerController>();
        //propertyViewerController.Init();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        lastCursorPosition = eventData.position;
        ShowInfo();
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        if(propertyViewerController != null) Destroy(propertyViewerController.gameObject);
    }
}
