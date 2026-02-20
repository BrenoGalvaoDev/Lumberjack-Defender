using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeLife : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float life;
    [SerializeField] PollingManager pollingManager;

    int lifeMax;

    List<GameObject> woodPool = new List<GameObject>();
    bool takeHit;
    private void Start()
    {
        pollingManager = FindObjectOfType<PollingManager>();
        life = 5;
        lifeMax = (int)life;
        woodPool = pollingManager.GetWoodPool();
    }

    private void OnDisable()
    {
        life = lifeMax;
    }

    public void TakeDamage(float damage)
    {
        if(takeHit) return;

        StartCoroutine(TakeHitCooldown(damage));
    }

    IEnumerator TakeHitCooldown(float damage)
    {
        takeHit = true;

        life -= damage;

        if (life <= 0)
        {
            Drop();
            gameObject.SetActive(false);
        }
        yield return new WaitForSeconds(0.5f);
        takeHit = false;
    }

    public void Drop() //depois trocar isso aqui, so os inimigos vao dropar moedas, as arvores vao dropar madeira
    {
        GameObject obj = woodPool.Find(x => !x.activeInHierarchy);

        if (obj != null)
        {
            obj.transform.position = transform.position;
            obj.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Axe"))
        {
            int damage = collision.gameObject.GetComponentInParent<PlayerAttack>().GetDamage();
            TakeDamage(damage);
        }
    }
}
