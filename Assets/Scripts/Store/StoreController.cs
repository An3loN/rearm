using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoreController : MonoBehaviour
{
    public static StoreController Instance;
    [NonSerialized] public int maxLevelReached;
    [SerializeField] public List<GunController> allGunControllers;
    [SerializeField] private ShopPageController shopPageController;
    [SerializeField] public Transform highPriorityCanvasTransform;
    private bool shopPageIsShown = false;
    // Start is called before the first frame update
    void Start()
    {
        Instance = this;
        maxLevelReached = DataController.LoadMaxLevelReached();
        //PlayerPrefs.DeleteAll();
        shopPageController.Init();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (shopPageIsShown)
            {
                shopPageController.Hide();
                shopPageIsShown = false;
            }
            else
            {
                shopPageController.Show();
                shopPageIsShown = true;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(1);
        }
    }
}
