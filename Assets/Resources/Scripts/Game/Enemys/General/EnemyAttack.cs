using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] float attackDamage = 10f;
    [SerializeField] float attackCooldown = 1.5f;

    float cooldownTimer;

    public float AttackDamage => attackDamage;

    #region Unity

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    #endregion

    #region Public API (Brain continues calling this)

    public bool CanAttack()
    {
        return cooldownTimer <= 0f;
    }

    public void ExecuteAttack()
    {
        if (!CanAttack())
            return;

        cooldownTimer = attackCooldown;
    }

    public void UpdateDamage(float value)
    {
        attackDamage += value;
    }

    #endregion
}
