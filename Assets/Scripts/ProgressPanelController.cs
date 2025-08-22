using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressPanelController : MonoBehaviour
{
    public static ProgressPanelController Instance;
    
    [SerializeField] private Text tierText;
    [SerializeField] private Text streakText;
    private int tier;
    public int Tier
    {
        get
        {
            return tier;
        }
        set
        {
            tier = value;
            if (tier > 5) tier = 5;
            tierText.text = "T" + tier;
        }
    }

    public int Streak
    {
        get
        {
            return Int32.Parse(streakText.text);
        }
        set
        {
            streakText.text = value.ToString();
        }
    }
    void Start()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
