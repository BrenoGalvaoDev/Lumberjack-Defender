using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

public class SpawnEnemysManager : MonoBehaviour
{
    #region REFERENCES

    [Header("Core References")]

    [SerializeField] private WaveDirector waveDirector;

    [SerializeField] private Collider2D spawnAreaCollider;

    [SerializeField] private PollingManager pollingManager;

    #endregion

    #region SPAWN VALIDATION

    [Header("Spawn Validation")]

    [SerializeField] private float spawnCheckRadius = 0.5f;
    [SerializeField] private LayerMask invalidSpawnLayers;
    [SerializeField] private int maxSpawnAttempts = 20;

    #endregion

    #region ENEMY TRACKING

    public List<GameObject> aliveEnemies = new List<GameObject>(); //deixar privado depois, só para debugar

    #endregion

    #region COST CONFIG

    [Header("Enemy Costs")]

    [SerializeField] private int normalCost = 1;

    [SerializeField] private int eliteCost = 3;

    [SerializeField] private int bossCost = 8;

    #endregion

    #region SPAWN CONTROL

    private bool spawningPaused;
    private bool spawningStopped;

    #endregion

    #region PUBLIC API (CALLED BY WAVEDIRECTOR)

    public async Task<bool> SpawnEnemyAsync(EnemyType type)
    {
        return await SpawnEnemyInternal(type);
    }

    async Task<bool> SpawnEnemyInternal(EnemyType type)
    {
        if (spawningStopped)
            return false;

        if (spawningPaused)
            return false;

        Vector2 spawnPosition;

        bool found = TryGetValidSpawnPosition(out spawnPosition);

        if (!found)
            return false;

        GameObject enemy = GetEnemyFromPool(type);

        if (enemy == null)
            return false;

        enemy.transform.position = spawnPosition;
        enemy.SetActive(true);

        aliveEnemies.Add(enemy);

        await Task.Yield();

        return true;
    }

    /// <summary>
    /// Chamado pelo WaveDirector para saber custo do inimigo.
    /// </summary>
    public int GetEnemyCost(EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Normal:
                return normalCost;

            case EnemyType.Elite:
                return eliteCost;

            case EnemyType.Boss:
                return bossCost;
        }

        return normalCost;
    }

    /// <summary>
    /// Chamado pelo WaveDirector antes de spawnar.
    /// </summary>
    public bool CanSpawn()
    {
        if (spawningStopped)
            return false;

        if (spawningPaused)
            return false;

        if (!GameManager.Instance.IsPlaying())
            return false;

        return true;
    }

    #endregion

    #region POSITION LOGIC

    bool TryGetValidSpawnPosition(out Vector2 validPosition)
    {
        Bounds bounds = spawnAreaCollider.bounds;

        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 randomPosition = new Vector2(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y)
            );

            bool blocked = Physics2D.OverlapCircle(
                randomPosition,
                spawnCheckRadius,
                invalidSpawnLayers
            );

            if (!blocked)
            {
                validPosition = randomPosition;
                return true;
            }
        }

        validPosition = Vector2.zero;
        return false;
    }

    #endregion

    #region POOL ACCESS

    GameObject GetEnemyFromPool(EnemyType type)
    {
        switch (type)
        {
            case EnemyType.Normal:

                return GetFromList(
                    pollingManager.GetEnemySkeletonPool()
                );

                
                case EnemyType.Elite:

                    return GetFromList(
                        pollingManager.GetEnemySkeletonElitePool()
                    );
                /*
                case EnemyType.Boss:

                    return GetFromList(
                        pollingManager.GetEnemyBossPool()
                    );
                */
        }

        return null;
    }

    GameObject GetFromList(List<GameObject> pool)
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeInHierarchy)
                return pool[i];
        }

        return null;
    }

    #endregion

    #region ENEMY REGISTRATION (CALLED BY ENEMY)

    /// <summary>
    /// Chamado pelo Enemy quando ele morre.
    /// </summary>
    public void UnregisterEnemy(GameObject enemy)
    {
        if (aliveEnemies.Contains(enemy))
        {
            aliveEnemies.Remove(enemy);
            waveDirector.UnregisterEnemy();
        }
    }

    #endregion

    #region PAUSE / STOP (CALLED BY GAMEMANAGER)

    public void PauseSpawning()
    {
        spawningPaused = true;
    }

    public void ResumeSpawning()
    {
        spawningPaused = false;
    }

    public void StopAllSpawning()
    {
        spawningStopped = true;
    }

    #endregion

    #region DEBUG

    public int GetAliveEnemyCount()
    {
        return aliveEnemies.Count;
    }

    #endregion
}
