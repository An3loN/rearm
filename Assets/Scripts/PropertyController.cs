using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PropertyController : MonoBehaviour
{
    [SerializeField] public RectTransform rectTransform;
    [SerializeField] private Text propertyNameText;
    [SerializeField] private Text valueText;
    [SerializeField] private Text upgradedValueText;

    public void Init(string property, string value)
    {
        upgradedValueText.enabled = false;
        propertyNameText.text = property;
        valueText.text = value;
    }

    public void Init(string property, string value, string upgradedValue)
    {
        propertyNameText.text = property;
        valueText.text = value;
        upgradedValueText.text = upgradedValue;
        if (upgradedValue != value)
        {
            upgradedValueText.color = new Color(0.54f,0.72f,0.53f);
        }
    }
}
