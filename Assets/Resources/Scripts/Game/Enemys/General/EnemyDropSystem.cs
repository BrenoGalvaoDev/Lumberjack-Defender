using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyLife))]
public class EnemyDropSystem : MonoBehaviour
{
    EnemyLife enemyLife;
    PollingManager poolingManager;


    List<GameObject> coinList = new List<GameObject>();

    private void Awake()
    {
        poolingManager = FindObjectOfType<PollingManager>();
        enemyLife = GetComponent<EnemyLife>();
    }

    private void Start()
    {
        coinList = poolingManager.GetCoinPool();
    }

    private void OnEnable()
    {
        enemyLife.OnDeath += Drop;
    }

    private void OnDisable()
    {
        enemyLife.OnDeath -= Drop;
    }

    public void Drop(EnemyType type)
    {
        GameObject obj = coinList.Find(x => !x.activeInHierarchy);
        if (obj != null)
        {
            Coin coin = obj.GetComponent<Coin>();
            if (coin != null)
            {
                switch (type)
                {
                    case EnemyType.Normal: coin.DropRate = Random.Range(1, 5); break;
                    case EnemyType.Elite: coin.DropRate = Random.Range(5, 10); break;
                    case EnemyType.Ranged: coin.DropRate = Random.Range(3, 6); break;
                    case EnemyType.Boss: coin.DropRate = Random.Range(50, 100); break;
                }
            }

            obj.transform.position = transform.position;
            obj.SetActive(true);
        }
    }
}
