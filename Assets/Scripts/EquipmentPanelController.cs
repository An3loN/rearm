using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentPanelController : MonoBehaviour
{
    public static EquipmentPanelController Instance;
    
    private List<EquipmentViewController> controllers = new List<EquipmentViewController>();
    [SerializeField] private EquipmentViewController equipmentViewController;
    [SerializeField] private RectTransform rectTransform;

    private void Start()
    {
        Instance = this;
    }

    public void SetEquipment(List<GameObject> gunObjects)
    {
        List<GunController> gunControllers = new List<GunController>();
        foreach (var gunObject in gunObjects)
        {
            gunControllers.Add(gunObject.GetComponent<GunController>());
        }
        if (controllers.Count != 0)
        {
            foreach (var controller in controllers)
            {
                Destroy(controller.gameObject);
            }
            controllers.Clear();
        }
        rectTransform.sizeDelta = new Vector2(gunControllers.Count * 96f, 96f);
        int counter = 0;
        foreach (var gunController in gunControllers)
        {
            EquipmentViewController controller = Instantiate(equipmentViewController.gameObject, transform).GetComponent<EquipmentViewController>();
            controller.Init(gunController);
            controller.rectTransform.anchoredPosition = new Vector2(48f+counter*96f,0);
            controllers.Add(controller);
            counter++;
        }
    }
}
