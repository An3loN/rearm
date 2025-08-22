using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FinalSceneController : MonoBehaviour
{
    [SerializeField] private Text text;
    [SerializeField] private Button button;
    private Image buttonImage;
    [SerializeField] private List<Sprite> likeSprites;
    private int counter = 10;
    private bool canLeave = false;
    private Text proshelText;
    
    void Start()
    {
        proshelText = gameObject.GetComponent<Text>();
    }

    private void Update()
    {
        if (canLeave)
        {
            if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.C) ||
                Input.GetKeyDown(KeyCode.Mouse0)
                || Input.GetKeyDown(KeyCode.Mouse1) || Input.GetKeyDown(KeyCode.Escape) ||
                Input.GetKeyDown(KeyCode.Space))
            {
                Application.Quit();
            }
    }
    }

    public void ChangeText()
    {
        proshelText.text = "ставь лайки";
    }
    
    public void OnMircanieEnd()
    {
        button.gameObject.SetActive(true);
        buttonImage = button.gameObject.GetComponent<Image>();
        buttonImage.sprite = likeSprites[counter - 1];
    }

    public void OnButtonClicked()
    {
        counter--;
        if (counter < 1)
        {
            Spasibo();
            return;
        }
        text.text = counter.ToString();
        buttonImage.sprite = likeSprites[counter - 1];
    }

    void Spasibo()
    {
        button.gameObject.SetActive(false);
        text.gameObject.SetActive(false);
        canLeave = true;
    }
    
}
