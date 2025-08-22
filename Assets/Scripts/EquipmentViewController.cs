using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentViewController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image equipmentImageRenderer;
    [SerializeField] public RectTransform rectTransform;
    [SerializeField] private GameObject propertyPanelObject;
    private GunController gunController;
    private PropertyViewerController propertyViewerController;

    public void Init(GunController gunController)
    {
        this.gunController = gunController;
        equipmentImageRenderer.sprite = gunController.centeredSprite;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        propertyViewerController = Instantiate(propertyPanelObject, eventData.position, quaternion.identity, transform).GetComponent<PropertyViewerController>();
        //propertyViewerController.Init(gunController.gunName, gunController.gunData.upgrageLevel, gunController.tier, gunController.centeredSprite, gunController.GetUpgradeInfo(gunController.gunData.upgrageLevel));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(propertyViewerController != null) Destroy(propertyViewerController.gameObject);
    }
}
