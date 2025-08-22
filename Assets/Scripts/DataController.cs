using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DataController
{
    
    public static int LoadMaxLevelReached()
    {
        if (!PlayerPrefs.HasKey("MaxLvlReached"))
        {
            PlayerPrefs.SetInt("MaxLvlReached", 0);
        }
        return PlayerPrefs.GetInt("MaxLvlReached");
    }

    public static void IncreaseMaxLevelReached()
    {
        PlayerPrefs.SetInt("MaxLvlReached",LoadMaxLevelReached() + 1);
    }

    public static void SaveMaxLvlReached(int level)
    {
        PlayerPrefs.SetInt("MaxLvlReached",level);
    }
}
