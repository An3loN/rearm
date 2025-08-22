using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BestStreakPanelController : MonoBehaviour
{
    [SerializeField] private Text streakText;
    // Start is called before the first frame update
    void Start()
    {
        streakText.text = DataController.LoadMaxLevelReached().ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
