using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class EnemyLife : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] int maxLife = 5;
    [SerializeField] Image healthBar;

    public UnityAction OnTakeHit;
    public UnityAction<EnemyType> OnDeath;

    float currentLife;
    bool isDead;
    EnemyType type;
    #region Unity

    private void Start()
    {
        type = GetComponent<EnemyBrainHub>()._enemyType;
    }

    private void OnDisable()
    {
        ResetLife();
    }

    #endregion

    #region Public API

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentLife -= damage;
        currentLife = Mathf.Clamp(currentLife, 0, maxLife);

        UpdateHealthBar();

        if (currentLife <= 0)
        {
            Die();
            return;
        }

        OnTakeHit?.Invoke();
    }

    public void ResetLife()
    {
        isDead = false;
        currentLife = maxLife;
        UpdateHealthBar();
    }

    public bool IsDead()
    {
        return isDead;
    }

    #endregion

    #region Internal

    void Die()
    {
        if (isDead) return;

        isDead = true;
        OnDeath?.Invoke(type);

        ResetLife();
    }

    void UpdateHealthBar()
    {
        if (healthBar != null)
            healthBar.fillAmount = (float)currentLife / maxLife;
    }

    #endregion

    #region Collision (Damage Source)

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Axe")) return;

        PlayerAttack playerAttack =
            collision.GetComponentInParent<PlayerAttack>();

        if (playerAttack != null)
        {
            TakeDamage((int)playerAttack.GetDamage());
        }
    }

    #endregion
}
