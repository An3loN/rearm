using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChooseWeaponView : MonoBehaviour, IPointerEnterHandler
{
    public void OnButtonPressed()
    {
        WeaponPanelController.Instance.RepickWeapon();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        WeaponPanelController.Instance.SetCursorPositionByTransform(transform);
    }
}
