using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class RewardController : MonoBehaviour
{
    private Reward reward;
    [SerializeField] public SpriteRenderer rewardSpriteRenderer;
    [SerializeField] private Text rewardTierText;
    [NonSerialized] public SpriteRenderer spriteRenderer;
    [NonSerialized] public bool playerIsNear = false;
    [NonSerialized] public bool canBeChosen = true;


    public struct Reward
    {
        public GameObject rewardObject;
        public Sprite sprite;
        public int tier;
    }

    private void Awake()
    {
        spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X) && canBeChosen)
        {
            if (playerIsNear)
            {
                OnChosen();
            }
        }
    }

    public void SetReward(Reward _reward)
    {
        reward = _reward;
        rewardSpriteRenderer.sprite = reward.sprite;
        rewardTierText.text = reward.tier.ToString();
    }

    public void OnChosen()
    {
        GameController.Instance.uncollectedRewards.Remove(reward);
        if (GameController.Instance.activeGunPool.Count < GameController.Instance.activeGunCount)
        {
            GameController.Instance.activeGunPool.Add(reward.rewardObject);
            EquipmentPanelController.Instance.SetEquipment(GameController.Instance.activeGunPool);
        }
        else
        {
            WeaponPanelController.Instance.gameObject.SetActive(true);
            WeaponPanelController.Instance.ShowWeaponMenu(reward.rewardObject);
            canBeChosen = false;
        }
        
        foreach (var _reward in LevelController.Instance.x3RewardPoints)
        {
            _reward.rewardSpriteRenderer.sprite = null;
            _reward.canBeChosen = false;
            _reward.rewardTierText.text = null;
        }

        foreach (var _reward in LevelController.Instance.x2RewardPoints)
        {
            _reward.rewardSpriteRenderer.sprite = null;
            _reward.canBeChosen = false;
            _reward.rewardTierText.text = null;
        }
    }
}
