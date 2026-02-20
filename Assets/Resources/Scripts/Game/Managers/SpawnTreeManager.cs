using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTreeManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float spawnTime;
    [SerializeField] Collider2D coll;
    [SerializeField] PollingManager pollingManager;

    List<GameObject> spawnTrees = new List<GameObject>();

    private void Start()
    {
        spawnTrees = pollingManager.GetTreePool();

        foreach (GameObject tree in spawnTrees)
        {
            SpawnTree();
        }

        InvokeRepeating(nameof(SpawnTree), spawnTime, spawnTime);
    }
    void SpawnTree()
    {
        GameObject tree = spawnTrees.Find(x => !x.activeInHierarchy);
        
        if(tree != null)
        {
            Vector3 randomPosition = GetRandomPosition();
            while (!IsPositionValid(randomPosition))
            {
                randomPosition = GetRandomPosition();
            }
            tree.transform.position = randomPosition;
            tree.SetActive(true);
        }
    }
    Vector3 GetRandomPosition()
    {
        return new Vector3(Random.Range(coll.bounds.min.x, coll.bounds.max.x), Random.Range(coll.bounds.min.y, coll.bounds.max.y), 0);
    }
    bool IsPositionValid(Vector3 position)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, 1.5f);
        foreach (Collider2D collider in colliders)
        {
            if (collider.CompareTag("Tree"))
            {
                return false;
            }
        }
        return true;
    }
}
