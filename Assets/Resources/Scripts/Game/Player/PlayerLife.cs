using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.Events;

public class PlayerLife : MonoBehaviour, IUpgradeable
{
    [Header("Player Life")]
    [SerializeField] float maxHealth = 100;

    float currentHealth;

    bool takeHit;

    public UnityAction<float, float> onHealthChanged;
    public UnityAction onPlayerDeath;
    public UnityAction onTakeHit;
    public float CurrentHealth { get => currentHealth; set => currentHealth = value; }
    public float MaxHealth { get => maxHealth; set => maxHealth = value; }

    private void Start()
    {
        maxHealth = PlayerPrefs.GetFloat("PlayerMaxLife", maxHealth);

        currentHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
        if(takeHit)
            return;
        StartCoroutine(TakeHitCountdown(damage));
    }

    public void Heal(float healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;
        onHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void ApplyUpgrade(EffectType type, float value)
    {
        UpdatePlayerLife(value);
    }


    public void UpdatePlayerLife(float update)
    {
        maxHealth += update;
        currentHealth = maxHealth;
        onHealthChanged?.Invoke(currentHealth, maxHealth);
        PlayerPrefs.SetFloat("PlayerMaxLife", maxHealth);
    }

    void PlayerDeath()
    {
        onPlayerDeath?.Invoke();
        StartCoroutine(Death());
        StopAllCoroutines();
    }

    IEnumerator TakeHitCountdown(float damage)
    {
        takeHit = true;

        currentHealth -= damage;
        onTakeHit?.Invoke();
        onHealthChanged?.Invoke(currentHealth, maxHealth);

        if(currentHealth <= 0)
        {
            PlayerDeath();
        }

        yield return new WaitForSeconds(1f);

        takeHit = false;
    }

    IEnumerator Death()
    {
        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("EnemyAttack"))
        {
            EnemyAttack enemyDamage = collision.GetComponentInParent<EnemyAttack>();
            if (enemyDamage != null)
            {
                TakeDamage(enemyDamage.AttackDamage);
            }
        }
    }
}
