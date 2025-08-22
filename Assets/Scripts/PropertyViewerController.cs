using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class PropertyViewerController : MonoBehaviour
{
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private Text nameText;
    [SerializeField] private Text upgrageLevelText;
    [SerializeField] private Text tierText;
    [SerializeField] private Image itemImageRenderer;
    [SerializeField] private Image upgradeIconRenderer;
    [SerializeField] private GameObject propertyObject;

    public void Init(string name, int level, int tier, Sprite sprite, Dictionary<string, string> properties)
    {
        FixPosition();
        nameText.text = name;
        upgrageLevelText.text = "+" + level;
        tierText.text = "Tier " + tier;
        itemImageRenderer.sprite = sprite;
        upgradeIconRenderer.enabled = false;
        int counter = 0;
        foreach (var propertyValuePair in properties)
        {
            PropertyController propertyController = Instantiate(propertyObject, transform).GetComponent<PropertyController>();
            counter++;
            propertyController.rectTransform.localPosition = new Vector3(30f, 40f, 0);
            propertyController.Init(propertyValuePair.Key, propertyValuePair.Value);
            rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, rectTransform.sizeDelta.y + 20f);
        }
    }
    public void Init(string name, int level, int tier, Sprite sprite, Dictionary<string, string> properties, Dictionary<string, string> upgradedProperties)
    {
        FixPosition();
        nameText.text = name;
        upgrageLevelText.text = "+" + level;
        tierText.text = "Tier " + tier;
        itemImageRenderer.sprite = sprite;
        int counter = 0;
        foreach (var propertyValuePair in properties)
        {
            PropertyController propertyController = Instantiate(propertyObject, transform).GetComponent<PropertyController>();
            counter++;
            propertyController.rectTransform.localPosition = new Vector3(30f, 40f, 0);
            propertyController.Init(propertyValuePair.Key, propertyValuePair.Value, upgradedProperties[propertyValuePair.Key]);
            rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, rectTransform.sizeDelta.y + 20f);
        }

        if (upgradedProperties.Count > properties.Count)
        {
            foreach (var propertyValuePair in upgradedProperties)
            {
                if (!properties.ContainsKey(propertyValuePair.Key))
                {
                    PropertyController propertyController = Instantiate(propertyObject, transform).GetComponent<PropertyController>();
                    counter++;
                    propertyController.rectTransform.localPosition = new Vector3(30f, 40f, 0);
                    propertyController.Init(propertyValuePair.Key,"" , propertyValuePair.Value);
                    rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, rectTransform.sizeDelta.y + 20f);
                }
            }
        }
    }

    void FixPosition()
    {
        if (rectTransform.position.x < 0)
        {
            rectTransform.position = new Vector3(0, rectTransform.position.y);
        }
        else if (rectTransform.position.x > 1920 - rectTransform.sizeDelta.x * 1.5f)
        {
            rectTransform.position = new Vector3(1920 - rectTransform.sizeDelta.x * 1.5f, rectTransform.position.y);
        }
        if (rectTransform.position.y < 0)
        {
            rectTransform.position = new Vector3(rectTransform.position.x, 0);
        }
        else if (rectTransform.position.y > 1080 - rectTransform.sizeDelta.y * 1.9f)
        {
            rectTransform.position = new Vector3(rectTransform.position.x, 1080 - rectTransform.sizeDelta.y * 1.9f);
        }
    }
}
