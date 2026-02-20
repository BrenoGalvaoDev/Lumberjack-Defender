using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Healing : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float destroyTime;
    [SerializeField] int minHealing;
    [SerializeField] int maxHealing;

    int heal;

    private void OnEnable()
    {
        StartCoroutine(DestroyAfterTime());
        heal = Random.Range(minHealing, maxHealing);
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
            collision.GetComponentInParent<PlayerLife>().Heal(heal);
            gameObject.SetActive(false);
        }
    }

}
