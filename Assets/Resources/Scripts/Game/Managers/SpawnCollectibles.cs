using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnCollectibles : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float radius = 8f;
    [SerializeField] float minInterval = 5f;
    [SerializeField] float maxInterval = 12f;
    [SerializeField] float spawnChance = 35f; 

    [Header("Pools")]
    [SerializeField] PollingManager pollingManager;
    [SerializeField] Transform playerTransform;
    [SerializeField] GameManager gameManager;
    [SerializeField] PlayerLife playerLife;

    bool playerTakeHit; 

    List<GameObject> coins;
    List<GameObject> healing;
    Coroutine spawnRoutine;

    void Start()
    {
        if (pollingManager == null)
        {
            Debug.LogError("PollingManager não atribuído!");
            return;
        }

        coins = pollingManager.GetCoinPool();
        healing = pollingManager.GetHealingPool();

        playerLife.onTakeHit += PlayerTakeHit;
    }

    void PlayerTakeHit()
    {
        if (playerTakeHit) return;
        playerTakeHit = true;

        float waitTime = Random.Range(minInterval, maxInterval);

        StartCoroutine(SpawnRoutine(waitTime));
    }

    IEnumerator SpawnRoutine(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        if (Random.value > spawnChance / 100f)
        {
            GameObject obj = GetRandomCollectible();

            if (obj != null)
            {
                obj.transform.position = GetRandomPosition();
                obj.SetActive(true);
            }
        }

        playerTakeHit = false;
    }

    GameObject GetRandomCollectible()
    {
        List<GameObject> selectedPool = Random.value > 0.8f ? coins : healing;
        return selectedPool?.Find(obj => !obj.activeInHierarchy);
    }

    Vector2 GetRandomPosition()
    {
        if (playerTransform == null) return Vector2.zero;

        // Área circular segura ao redor do player
        Vector2 playerPos = playerTransform.position;
        Vector2 randomDir = Random.insideUnitCircle.normalized * Random.Range(radius * 0.6f, radius);
        return playerPos + randomDir;
    }

    // DEBUG Gizmos
    void OnDrawGizmosSelected()
    {
        if (playerTransform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(playerTransform.position, radius);
        }
    }
}
