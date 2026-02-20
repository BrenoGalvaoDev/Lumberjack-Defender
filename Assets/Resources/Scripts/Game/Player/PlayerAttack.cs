using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class PlayerAttack : MonoBehaviour, IUpgradeable
{
    [Header("Components")]
    [SerializeField] PlayerAnimation anim;
    [SerializeField] PlayerLife playerLife;
    [SerializeField] Rigidbody2D rb;

    [Header("Settings")]
    [SerializeField] float damage;
    [SerializeField] float attackCooldown;

    bool isAttacking, isWalking, isDeath;

    private void Start()
    {
        damage = PlayerPrefs.GetFloat("PlayerDamage", damage);
        attackCooldown = PlayerPrefs.GetFloat("PlayerAttackCooldown", attackCooldown);
    }

    private void OnEnable()
    {
        playerLife.onPlayerDeath += OnDeath;
    }
    private void OnDisable()
    {
        playerLife.onPlayerDeath -= OnDeath;
    }

    private void Awake()
    {
        if(rb == null) rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (IsWalking()||isAttacking || isDeath) return;

        if (RadiusCheck(1.5f, LayerMask.GetMask("Tree"))) StartAttack();
        if (RadiusCheck(1.5f, LayerMask.GetMask("Enemy Body"))) StartAttack();

    }
    public void StartAttack()
    {
        if (isAttacking) return;

        int index = 0;
        anim.SetAttack(index);
        StartCoroutine(CountdownAttack());
    }

    IEnumerator CountdownAttack()
    {
        isAttacking = true;
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    #region Check

    bool RadiusCheck(float radius, int layerMaskIndex)
    {
        return Physics2D.OverlapCircle(transform.position, radius, layerMaskIndex) != null;
    }

    public bool IsWalking()
    {
        isWalking = rb.velocity.sqrMagnitude > 0.01f;
        return isWalking;
    }

    #endregion

    #region External Dependencies

    public void ApplyUpgrade(EffectType type, float value)
    {
        switch (type)
        {
            case EffectType.Damage: damage += value; break;
            case EffectType.AttackSpeed: attackCooldown -= value; break;
        }

        PlayerPrefs.SetFloat("PlayerDamage", damage);
        PlayerPrefs.SetFloat("PlayerAttackCooldown", attackCooldown);
    }

    public int GetDamage()
    {
        return (int)damage;
    }

    void OnDeath()
    {
        isDeath = true;
    }
    #endregion
}