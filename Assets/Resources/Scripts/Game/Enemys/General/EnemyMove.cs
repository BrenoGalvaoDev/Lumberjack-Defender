using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMove : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] EnemyFlip enemyFlip;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 3f;
    [SerializeField] Transform finalTarget;

    [Header("Detection")]
    [SerializeField] float detectionRadius = 5f;
    [SerializeField] LayerMask playerLayer;

    [Header("Attack")]
    [SerializeField] float attackDistance = 1.2f;

    Rigidbody2D rb;
    Transform currentTarget;

    #region Unity

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (finalTarget == null)
        {
            GameObject targetObj = GameObject.Find("FinalTarget");
            if (targetObj != null)
                finalTarget = targetObj.transform;
        }

        currentTarget = finalTarget;
    }

    #endregion

    #region Public API (Brain calls this)

    public void HandleMovement()
    {
        UpdateTarget();

        if (currentTarget == null)
        {
            Stop();
            return;
        }

        Vector2 direction =
            (currentTarget.position - transform.position).normalized;

        Move(direction);
    }

    public void Stop()
    {
        rb.velocity = Vector2.zero;
    }

    public bool IsInAttackRange()
    {
        if (currentTarget == null)
            return false;

        float sqrDistance =
            (currentTarget.position - transform.position).sqrMagnitude;

        return sqrDistance <= attackDistance * attackDistance;
    }

    #endregion

    #region Internal Logic

    void Move(Vector2 direction)
    {
        rb.velocity = direction * moveSpeed;
        enemyFlip?.Flip(rb.velocity.x);
    }

    void UpdateTarget()
    {
        Transform player = DetectPlayer();

        if (player == null)
        {
            currentTarget = finalTarget;
            return;
        }

        float playerSqrDistance =
            (player.position - transform.position).sqrMagnitude;

        float finalTargetSqrDistance =
            (finalTarget.position - transform.position).sqrMagnitude;

        currentTarget =
            finalTargetSqrDistance <= playerSqrDistance
                ? finalTarget
                : player;
    }

    Transform DetectPlayer()
    {
        Collider2D hit = Physics2D.OverlapCircle(
            transform.position,
            detectionRadius,
            playerLayer
        );

        return hit != null ? hit.transform : null;
    }

    #endregion

    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }

    #endregion
}
