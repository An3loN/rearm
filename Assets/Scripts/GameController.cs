using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class GameController : MonoBehaviour
{
    [NonSerialized] public static GameController Instance;
    
    [NonSerialized] public LevelController activeLevelController;
    [NonSerialized] public List<RewardController.Reward> uncollectedRewards = new List<RewardController.Reward>();
    public bool spawn;
    [SerializeField] private ProgressPanelController progressPanelController;
    [SerializeField] private EquipmentPanelController equipmentPanelController;
    [SerializeField] GameObject box;
    [SerializeField] Transform chevikTransform;
    [SerializeField] Text scoreText;
    [SerializeField] GameObject pausePanel;
    [SerializeField] private List<GameObject> levels;
    [SerializeField] public List<GunController> allGunControllers;
    [SerializeField] private List<GameObject> gunRewards;
    [SerializeField] private List<GameObject> effectRewards;
    [SerializeField] public WeaponPanelController weaponPanelController;
    public List<GameObject> activeGunPool;
    private List<RewardController.Reward> rewards = new List<RewardController.Reward>();
    public GameObject activeBox;
    private GameObject activeLevel;
    public int currentGunID;
    public int activeGunCount = 3;
    public bool levelIsFinished = false;
    public bool isPaused = false;
    float length = 0;
    List<float> lengthList = new List<float>();
    GameObject currentGun;
    private int currentScore;
    private int completedLevels = -1;
    
    public GameObject CurrentGun
    {
        get { return currentGun; }
        set 
        {
            if (currentGun != null) Destroy(currentGun);
            currentGun = Instantiate(value, chevikTransform);
            GunController gunController = currentGun.GetComponent<GunController>();
            gunController.playerTransform = chevikTransform;
        }
    }
    
    void Start()
    {
        Instance = this;
        WeaponPanelController.Instance = weaponPanelController;
        SetGunsByLoadedData();
        
        RewardsInit();
        SetLevel(levels[0]);
        SetPossibleRewards();

        Physics2D.IgnoreLayerCollision(12, 9);
        Physics2D.IgnoreLayerCollision(12, 11);
        equipmentPanelController.SetEquipment(activeGunPool);
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
            {
                PauseGame();
                OpenMenu();
            }
            else
            {
                CloseMenu();
                ResumeGame();
            }
        }
    }

    void SetGunsByLoadedData()
    {
        activeGunPool = new List<GameObject>();
        int maxLevelReached = DataController.LoadMaxLevelReached();
        foreach (GunController gunController in allGunControllers)
        {
            if (gunController.tier <= maxLevelReached)
                activeGunPool.Add(gunController.gameObject);
        }
    }
    public void IncreaseScore()
    {
        currentScore--;
        scoreText.text = currentScore.ToString();
        //delete
        if (currentScore == 0)
        {
            DestroyCurrentGun();
            spawn = false;
            activeLevelController.ClearEnemies();
            levelIsFinished = true;
            activeLevelController.OnColmpletion();
        }
        else SpawnBox();
        //
    }

    void BoxSpawnerInit()
    {
        length = 0;
        lengthList.Clear();
        for (int i = 0; i < activeLevelController.boxSpawnPoints.Count / 2 * 2; i = i + 2)
        {
            length += activeLevelController.boxSpawnPoints[i + 1].x - activeLevelController.boxSpawnPoints[i].x;
            lengthList.Add(activeLevelController.boxSpawnPoints[i + 1].x - activeLevelController.boxSpawnPoints[i].x);
        }  
    }

    void RewardsInit()
    {
        rewards = new List<RewardController.Reward>();
        if (gunRewards != null)
        {
            foreach (var gunReward in gunRewards)
            {
                GunController gunRewardController = gunReward.gameObject.GetComponent<GunController>();
                rewards.Add(new RewardController.Reward()
                {
                    rewardObject = gunReward,
                    sprite = gunRewardController.centeredSprite,
                    tier = gunRewardController.tier
                });
            }
        }
        
        if (effectRewards != null)
        {
            foreach (var effectReward in effectRewards)
            {
                //import some effeft script
                rewards.Add(new RewardController.Reward()
                {
                    rewardObject = effectReward,
                    
                });
            }
        }
    }
    public void SpawnBox()
    {
        float dropPoint = Random.Range(0f, length);
        for (int i = 0; i < activeLevelController.boxSpawnPoints.Count / 2 * 2; i = i + 2)
        {
            if (dropPoint <= lengthList[i / 2]) 
            {
                Vector2 spawnPosition = new Vector2(activeLevelController.boxSpawnPoints[i].x + dropPoint, activeLevelController.boxSpawnPoints[i].y);
                activeBox = Instantiate(box, spawnPosition, Quaternion.identity);
                BoxScript boxScript = activeBox.GetComponent<BoxScript>();
                boxScript.Init(this);
                return;
            }
            dropPoint -= lengthList[i / 2];
        }
    }

    void SetLevel(GameObject levelObject)
    {

        if (activeLevel != null)
        {
            Destroy(activeLevel);
        }

        activeLevel = Instantiate(levelObject);
        activeLevelController = activeLevel.GetComponent<LevelController>();
        //return after deleting
        //currentScore = activeLevelController.scoreToFinish;
        //scoreText.text = currentScore.ToString();
        
        levelIsFinished = false;
        LevelController.Instance = activeLevelController;
        StartCoroutine(activeLevelController.EnemySpawner());
        chevikTransform.position = activeLevelController.chevickSpawnTransform.position;
        BoxSpawnerInit();
        SpawnBox();
        currentGunID = Random.Range(0, activeGunPool.Count - 1);
        CurrentGun = activeGunPool[currentGunID];
        completedLevels++;
        progressPanelController.Streak = completedLevels;
        //delete
        progressPanelController.Tier = Mathf.FloorToInt(progressPanelController.Streak/2f) + 1;
        //currentScore = 3 + progressPanelController.Tier;
        currentScore = 2;
        scoreText.text = currentScore.ToString();
        if(completedLevels > DataController.LoadMaxLevelReached()) DataController.IncreaseMaxLevelReached();
        //
        equipmentPanelController.gameObject.SetActive(false);
     }

    void SetPossibleRewards()
    {
        foreach (var reward in rewards)
        {
            if (activeGunPool.All(gun => gun != reward.rewardObject))
            {
                uncollectedRewards.Add(reward);
            }
        }
    }

    public void SetNextLevel()
    {
        spawn = true;
        SetLevel(completedLevels+1 > levels.Count -1 ? levels[levels.Count-1] : levels[completedLevels+1]);
    }

    
    public void DestroyCurrentGun()
    {
        Destroy(CurrentGun);
    }
    void PauseGame()
    {
        equipmentPanelController.gameObject.SetActive(true);
        Time.timeScale = 0;
        isPaused = true;
    }

    void ResumeGame()
    {
        equipmentPanelController.gameObject.SetActive(false);
        Time.timeScale = 1;
        isPaused = false;
    }

    void OpenMenu()
    {
        pausePanel.SetActive(true);
    }
    
    void CloseMenu()
    {
        pausePanel.SetActive(false);
    }

    public void OnContinueButtonPressed()
    {
        CloseMenu();
        ResumeGame();
    }

    public void OnMainMenuButtonPressed()
    {
        SceneManager.LoadScene(0);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

