using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    PlayerLife playerLife;
    PlayerAttack playerAttack;
    Animator animator;

    bool isDeath;

    private void OnEnable()
    {
        playerLife.onPlayerDeath += OnDeath;
        playerLife.onTakeHit += OnHit;
    }
    private void OnDisable()
    {
        playerLife.onPlayerDeath -= OnDeath;
        playerLife.onTakeHit -= OnHit;
    }

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerLife = GetComponent<PlayerLife>();
        animator = GetComponent<Animator>();
    }

    public void SetMove(int i)
    {
        animator.SetInteger("Move", i);
    }

    // i = index das animações
    // 0 ataque circular
    public void SetAttack(int i)
    {
        switch (i)
        {
            case 0:
                animator.SetTrigger("Axe");
                    break;
        }
    }

    public void OnHit()
    {
        if (isDeath) return;

        animator.SetTrigger("Hurt");
    }

    void OnDeath()
    {
        if (isDeath) return;

        isDeath = true;
        animator.SetTrigger("Death");
    }
}
