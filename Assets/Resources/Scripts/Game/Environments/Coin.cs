using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float destroyTime;

    int dropRate;

    public int DropRate { get => dropRate; set => dropRate = value; }

    private void OnEnable()
    {
        StartCoroutine(DestroyAfterTime());
        if(dropRate < 1) dropRate = Random.Range(1, 5);
    }
    IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(destroyTime);
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponentInParent<PlayerResources>().ManagerCoin(dropRate);
            gameObject.SetActive(false);
        }
    }
}
