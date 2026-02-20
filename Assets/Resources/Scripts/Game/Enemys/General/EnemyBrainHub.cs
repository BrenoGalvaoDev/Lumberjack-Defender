using System.Collections;
using UnityEngine;

public enum EnemyType
{
    Normal,
    Ranged,
    Elite,
    Boss
}

public enum EnemyState
{
    Idle,
    Move,
    Attack,
    TakeHit,
    Dead
}



[RequireComponent(typeof(EnemyMove), typeof(EnemyLife), typeof(EnemyAttack))]
[RequireComponent(typeof(EnemyAnimator))]

public class EnemyBrainHub : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameManager gameManager;
    [SerializeField] EnemyAnimator anim;
    [SerializeField] EnemyAttack enemyAttack;
    [SerializeField] EnemyLife enemyLife;
    [SerializeField] EnemyMove enemyMove;

    [Header("Settings")]
    [SerializeField] EnemyType enemyType;
    [SerializeField] float hitDuration = 0.4f;
    [SerializeField] float deathDuration = 2f;

    SpawnEnemysManager spawn;

    EnemyState currentState;
    bool isPaused;

    float stateTimer;

    public SpawnEnemysManager Spawn { get => spawn; set => spawn = value; }
    public EnemyType _enemyType { get => enemyType; set => enemyType = value; }

    #region Unity

    private void Awake()
    {
        gameManager ??= FindObjectOfType<GameManager>();

        anim ??= GetComponent<EnemyAnimator>();
        enemyAttack ??= GetComponent<EnemyAttack>();
        enemyLife ??= GetComponent<EnemyLife>();
        enemyMove ??= GetComponent<EnemyMove>();
    }

    private void OnEnable()
    {
        if (gameManager != null)
            gameManager.onPauseGame += SetPause;

        anim.ResetAnimator();

        currentState = EnemyState.Idle;

        enemyLife.OnDeath += HandleDeath;
        enemyLife.OnTakeHit += HandleTakeHit;
    }

    private void OnDisable()
    {
        if (gameManager != null)
            gameManager.onPauseGame -= SetPause;

        enemyLife.OnDeath -= HandleDeath;
        enemyLife.OnTakeHit -= HandleTakeHit;
    }

    private void Update()
    {
        if (isPaused) return;

        StateUpdate();
    }

    #endregion

    #region State Machine

    void ChangeState(EnemyState newState)
    {
        if (currentState == EnemyState.Dead)
            return;

        OnExitState(currentState);

        currentState = newState;
        stateTimer = 0f;

        OnEnterState(newState);
    }

    void StateUpdate()
    {
        stateTimer += Time.deltaTime;

        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdle();
                break;

            case EnemyState.Move:
                UpdateMove();
                break;

            case EnemyState.Attack:
                UpdateAttack();
                break;

            case EnemyState.TakeHit:
                UpdateTakeHit();
                break;

            case EnemyState.Dead:
                UpdateDead();
                break;
        }
    }

    void OnEnterState(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.Idle:
                enemyMove.Stop();
                anim.PlayIdle();
                break;

            case EnemyState.Move:
                anim.PlayMove();
                break;

            case EnemyState.Attack:
                enemyMove.Stop();
                anim.PlayAttack();
                enemyAttack.ExecuteAttack();
                break;

            case EnemyState.TakeHit:
                enemyMove.Stop();
                anim.PlayHit();
                break;

            case EnemyState.Dead:
                enemyMove.Stop();
                anim.PlayDeath();
                break;
        }
    }

    void OnExitState(EnemyState state)
    {
        // reservado para expansão futura
    }

    #endregion

    #region State Updates

    void UpdateIdle()
    {
        ChangeState(EnemyState.Move);
    }

    void UpdateMove()
    {
        if (enemyMove.IsInAttackRange())
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        enemyMove.HandleMovement();
    }

    void UpdateAttack()
    {
        if (!enemyMove.IsInAttackRange())
        {
            ChangeState(EnemyState.Move);
            return;
        }

        if (enemyAttack.CanAttack())
        {
            anim.PlayAttack();
            enemyAttack.ExecuteAttack();
        }
    }

    void UpdateTakeHit()
    {
        if (stateTimer >= hitDuration)
        {
            ChangeState(EnemyState.Move);
        }
    }

    void UpdateDead()
    {
        if (stateTimer >= deathDuration)
        {
            StartCoroutine(ResteStatus());
        }
    }

    #endregion

    #region External Events

    void HandleTakeHit()
    {
        if (currentState == EnemyState.Dead) return;

        ChangeState(EnemyState.TakeHit);
    }

    void HandleDeath(EnemyType t)
    {
        ChangeState(EnemyState.Dead);
        spawn.UnregisterEnemy(this.gameObject);
    }

    void SetPause(bool pause)
    {
        isPaused = pause;

        if (pause)
            enemyMove.Stop();
    }

    #endregion

    #region Coroutines

    IEnumerator ResteStatus()
    {
        yield return new WaitForSeconds(0.1f);
        anim.ResetAnimator();
        currentState = EnemyState.Idle;
        yield return null;

        gameObject.SetActive(false);
    }

    #endregion
}
