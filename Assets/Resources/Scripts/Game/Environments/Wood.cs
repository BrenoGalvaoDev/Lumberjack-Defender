using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wood : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float destroyTime;
    private void OnEnable()
    {
        StartCoroutine(DestroyAfterTime());
    }
    IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(destroyTime);
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            int dropRate = Random.Range(1, 5);
            collision.GetComponentInParent<PlayerResources>().ManagerWood(dropRate);
            gameObject.SetActive(false);
        }
    }
}
