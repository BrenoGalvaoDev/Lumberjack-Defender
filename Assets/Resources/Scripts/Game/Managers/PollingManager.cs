using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PollingManager : MonoBehaviour
{
    #region Collectibles
    [Header("Collectibles")]
    [SerializeField] GameObject treePrefab;
    [SerializeField] int treePooling;
    [SerializeField] Transform treeContainer;

    [Space(5f), SerializeField] GameObject woodPrefab;
    [SerializeField] int woodPooling;
    [SerializeField] Transform woodContainer;

    [Space(5f), SerializeField] GameObject coinPrefab;
    [SerializeField] int coinPooling;
    [SerializeField] Transform coinContainer;

    [Space(5f), SerializeField] GameObject arrowPrefab;
    [SerializeField] int arrowPooling;
    [SerializeField] Transform arrowContainer;

    [Space(5f), SerializeField] GameObject healingPrefab;
    [SerializeField] int healingPooling;
    [SerializeField] Transform healingContainer;
    #endregion

    #region Enemies
    [Space(15),Header("Enemies")]
    [Space(5f), SerializeField] GameObject enemySkeletonPrefab;
    [SerializeField] int enemySkeletonPooling;
    [SerializeField] Transform enemySkeletonContainer;

    [Space(5f), SerializeField] GameObject enemySkeletonElitePrefab;
    [SerializeField] int enemySkeletonElitePooling;
    [SerializeField] Transform enemySkeletonEliteContainer;

    [Space(5f), SerializeField] GameObject enemyGhostPrefab;
    [SerializeField] int enemyGhostPooling;
    [SerializeField] Transform enemyGhostContainer;
    #endregion
    [Header("Components")]
    [SerializeField] SpawnEnemysManager spawnEnemyManager;

    List<GameObject> treePool, woodPool, coinPool, healingPool, enemySkeletonPool, enemySkeletonElitePool, enemyGhostPool, arrowsPool;

    void Awake()
    {
        PoolCollectibles();
        PoolEnemies();
    }

    void PoolCollectibles()
    {
        Pooling(treePrefab, treePooling, treePool = new List<GameObject>(), treeContainer);
        Pooling(woodPrefab, woodPooling, woodPool = new List<GameObject>(), woodContainer);
        Pooling(coinPrefab, coinPooling, coinPool = new List<GameObject>(), coinContainer);
        Pooling(arrowPrefab, arrowPooling, arrowsPool = new List<GameObject>(), arrowContainer);
        Pooling(healingPrefab, healingPooling, healingPool = new List<GameObject>(), healingContainer);

    }

    void PoolEnemies()
    {
        Pooling(enemySkeletonPrefab, enemySkeletonPooling, enemySkeletonPool = new List<GameObject>(), enemySkeletonContainer);
        Pooling(enemySkeletonElitePrefab, enemySkeletonElitePooling, enemySkeletonElitePool = new List<GameObject>(), enemySkeletonEliteContainer);
        //Pooling(enemyGhostPrefab, enemyGhostPooling, enemyGhostPool = new List<GameObject>(), enemyContainer);
    }

    void Pooling(GameObject obj, int pool, List<GameObject> list, Transform container)
    {
        for (int i = 0; i < pool; i++)
        {
            GameObject newObj = Instantiate(obj);
            newObj.transform.SetParent(container);
            newObj.SetActive(false);
            if (newObj.GetComponent<EnemyBrainHub>())
            {
                newObj.GetComponent<EnemyBrainHub>().Spawn = spawnEnemyManager;
            }
            list.Add(newObj);
        }
    }

    public List<GameObject> GetTreePool()
    {
        return treePool;
    }
    public List<GameObject> GetWoodPool()
    {
        return woodPool;
    }
    public List<GameObject> GetCoinPool()
    {
        return coinPool;
    }
    public List<GameObject> GetEnemySkeletonPool()
    {
        return enemySkeletonPool;
    }
    public List<GameObject> GetEnemySkeletonElitePool()
    {
        return enemySkeletonElitePool;
    }
    public List<GameObject> GetEnemyGhostPool()
    {
        return enemyGhostPool;
    }

    public List<GameObject> GetArrowsPool()
    {
        return arrowsPool;
    }

    public List<GameObject> GetHealingPool()
    {
        return healingPool;
    }
}
