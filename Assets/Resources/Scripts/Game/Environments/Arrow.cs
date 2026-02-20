using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Arrow : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float lifetime = 3f; // Timeout

    Rigidbody2D rb;
    Transform target;
    float damage;
    float spawnTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        spawnTime = Time.time;
    }

    void FixedUpdate()
    {
        if (target == null)
        {
            ReturnToPool();
            return;
        }

        // Movement
        Vector2 direction = (target.position - transform.position).normalized;
        rb.velocity = direction * moveSpeed;

        //Rotate
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void Update()
    {
        // Timeout
        if (Time.time - spawnTime > lifetime)
        {
            ReturnToPool();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyLife enemyLife = collision.GetComponentInParent<EnemyLife>();
            if (enemyLife != null)
                enemyLife.TakeDamage(damage);

            ReturnToPool();
        }
    }

    void ReturnToPool()
    {
        target = null;
        rb.velocity = Vector2.zero;
        gameObject.SetActive(false);
    }

    // API PÚBLICA
    public void SetTarget(Transform t) => target = t;
    public void SetDamage(float dmg) => damage = dmg;
}
