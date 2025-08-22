using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class LevelController : MonoBehaviour
{
    public static LevelController Instance;
    [SerializeField] public Transform SpawnPointTransform;
    [SerializeField] public List<Vector2> boxSpawnPoints;
    [SerializeField] GameObject jora;
    [SerializeField] GameObject bigJora;
    [SerializeField] public Transform chevickSpawnTransform;
    [SerializeField] public GameObject gates;
    [SerializeField] private GameObject x3RewardObject;
    [SerializeField] private GameObject x2RewardObject;
    [SerializeField] private int tier = 1;
    [SerializeField] public int scoreToFinish = 20;
    public List<RewardController.Reward> Rewards;
    [NonSerialized] public List<RewardController> x3RewardPoints = new List<RewardController>();
    [NonSerialized] public List<RewardController> x2RewardPoints = new List<RewardController>();
    EnemyController enemyController;
    [NonSerialized] public List<GameObject> enemies = new List<GameObject>();

    void Awake()
    {
        x3RewardPoints.AddRange(x3RewardObject.transform.GetComponentsInChildren<RewardController>());
        x2RewardPoints.AddRange(x2RewardObject.transform.GetComponentsInChildren<RewardController>());
    }
    private void OnDrawGizmosSelected()
    {
        if (boxSpawnPoints != null)
        {
            foreach(Vector2 spawnPoint in boxSpawnPoints) Gizmos.DrawSphere(spawnPoint, 0.5f);
            for (int i = 0; i < boxSpawnPoints.Count / 2 * 2; i = i + 2) Gizmos.DrawLine(boxSpawnPoints[i], boxSpawnPoints[i + 1]);
        }
        
    }
    void EnemySpawn(GameObject enemy, EnemyController.Direction dir)
    {
        if (SpawnPointTransform == null) return;
        enemyController = Instantiate(enemy, SpawnPointTransform.position, Quaternion.identity).GetComponent<EnemyController>();
        enemyController.direction = dir;
        enemyController.Init(SpawnPointTransform);
        enemies.Add(enemyController.gameObject);
    }

    IEnumerator TripleJoraSpawn()
    {
        EnemyController.Direction dir = Random.Range(0, 2) == 0 ? EnemyController.Direction.right : EnemyController.Direction.left;
        EnemySpawn(jora, dir);
        yield return new WaitForSeconds(0.25f);
        EnemySpawn(jora, dir);
        yield return new WaitForSeconds(0.25f);
        EnemySpawn(jora, dir);
    }

    public IEnumerator EnemySpawner()
    {
        while (GameController.Instance.spawn)
        {
            int jopa = Random.Range(0, 6);
            if (jopa < 4)
            {
                EnemySpawn(jora, Random.Range(0, 2) == 0 ? EnemyController.Direction.right : EnemyController.Direction.left);
            }
            else if (jopa == 4)
            {
                EnemySpawn(bigJora, Random.Range(0, 2) == 0 ? EnemyController.Direction.right : EnemyController.Direction.left);
            }
            else
            {
                if (this == null) break;
                StartCoroutine(nameof(TripleJoraSpawn));
            }
            yield return new WaitForSeconds(3f);
        }
    }

    public void ClearEnemies()
    {
        StopCoroutine(nameof(EnemySpawner));
        StopCoroutine(nameof(TripleJoraSpawn));
        StopAllCoroutines();
        foreach (var jora in enemies)
        {
            Destroy(jora);
        }
        enemies.Clear();
    }

    public void OnColmpletion()
    {
        GiveRewards();
        gates.SetActive(true);
    }

    private void GiveRewards()
    {
      
    }
}
