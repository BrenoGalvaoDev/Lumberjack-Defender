using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GateLife : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float life = 10;
    [SerializeField] float maxLife = 10;

    [SerializeField] GateManager gateManager;


    public float Life { get => life; set => life = value; }
    public float MaxLife { get => maxLife; set => maxLife = value; }


    public UnityAction onDestroyed;
    public UnityAction<float, float> gateCurrentLife;

    float currentLife;
    bool takeHit, destroyed;

    private void OnEnable()
    {
        currentLife = maxLife;
        gateManager.updateGateLife += UpdateLife;
        gateManager.restoreGateLife += RestoreLife;
    }
    private void OnDisable()
    {
        gateManager.updateGateLife -= UpdateLife;
        gateManager.restoreGateLife -= RestoreLife;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyAttack"))
        {
            float? damage = collision.gameObject.GetComponentInParent<EnemyAttack>().AttackDamage;
            if (damage != null)
            {
                TakeHit((float)damage);
            }
        }
    }

    void TakeHit(float damage)
    {
        if (takeHit || destroyed) return;

        takeHit = true;

        currentLife -= damage;

        gateCurrentLife?.Invoke(currentLife, maxLife);

        if (currentLife < 0)
        {
            onDestroyed?.Invoke();

            destroyed = true;

            gameObject.SetActive(false);

            return;
        }
        takeHit = false;
    }


    #region PUBLIC API >>> CALLED BY GATEMANAGER
    public void UpdateLife(float update)
    {
        maxLife += update;
        currentLife = maxLife;

        gateCurrentLife?.Invoke(currentLife, maxLife);
    }

    public void RestoreLife(float rest)
    {
        if (currentLife >= maxLife) return;

        currentLife += rest;

        gateCurrentLife?.Invoke(currentLife, maxLife);
    }

    #endregion
}