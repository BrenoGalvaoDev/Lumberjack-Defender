using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyAnimator : MonoBehaviour
{
    Animator animator;

    static readonly int MoveHash = Animator.StringToHash("Move");
    static readonly int AttackHash = Animator.StringToHash("Attack");
    static readonly int HurtHash = Animator.StringToHash("Hurt");
    static readonly int DeathHash = Animator.StringToHash("Death");

    bool isDead;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    #region Public API (Brain controls this)

    public void ResetAnimator()
    {
        animator.Rebind();
        animator.Update(0f);
        animator.Play("Idle");
    }

    public void PlayIdle()
    {
        if (isDead) return;

        animator.SetInteger(MoveHash, 0);
    }

    public void PlayMove()
    {
        if (isDead) return;

        animator.SetInteger(MoveHash, 1);
    }

    public void PlayAttack()
    {
        if (isDead) return;

        animator.ResetTrigger(HurtHash);
        animator.SetTrigger(AttackHash);
    }

    public void PlayHit()
    {
        if (isDead) return;

        animator.ResetTrigger(AttackHash);
        animator.SetTrigger(HurtHash);
    }

    public void PlayDeath()
    {
        if (isDead) return;

        isDead = true;

        animator.ResetTrigger(AttackHash);
        animator.ResetTrigger(HurtHash);
        animator.SetInteger(MoveHash, 0);
        animator.SetTrigger(DeathHash);
    }

    #endregion
}
