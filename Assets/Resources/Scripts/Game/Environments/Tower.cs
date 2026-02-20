using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour, IUpgradeable
{
    [Header("Settings")]
    [SerializeField] float damage = 25f;
    [SerializeField] float radius = 5f;
    [SerializeField] float attackSpeed = 1.5f; // Segundos entre ataques
    [SerializeField] bool  isTowerRight;

    [Header("Components")]
    [SerializeField] PollingManager pollingManager;
    [SerializeField] GameManager gameManager;
    [SerializeField] LayerMask enemyLayer;

    List<GameObject> arrows;
    float attackTimer;
    bool isPaused;

    #region UNITY
    void Start()
    {
        if (pollingManager != null)
            arrows = pollingManager.GetArrowsPool();

        LoadInfo();
    }

    private void OnEnable()
    {
        if (gameManager != null)
            gameManager.onPauseGame += SetPaused;
    }
    private void OnDisable()
    {
        if(gameManager != null)
            gameManager.onPauseGame -= SetPaused;
    }

    void Update()
    {
        if (isPaused) return;

        attackTimer += Time.deltaTime;
        if (attackTimer >= attackSpeed)
        {
            Attack();
            attackTimer = 0f;
        }
    }

    #endregion

    void Attack()
    {
        Transform target = GetNearestTarget();
        if (target == null) return;

        GameObject arrow = GetArrow();
        if (arrow != null)
        {
            Arrow arrowScript = arrow.GetComponent<Arrow>();
            arrowScript.SetDamage(damage);
            arrowScript.SetTarget(target);
            arrow.transform.position = transform.position;
            arrow.SetActive(true);
        }
    }

    Transform GetNearestTarget()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, radius, enemyLayer);
        if (enemies.Length == 0) return null;

        // Pega o MAIS PRÓXIMO (prioridade)
        Transform nearest = null;
        float closestDist = float.MaxValue;
        foreach (var enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                nearest = enemy.transform;
            }
        }
        return nearest;
    }

    GameObject GetArrow()
    {
        foreach (GameObject arrow in arrows)
        {
            if (!arrow.activeInHierarchy)
                return arrow;
        }
        Debug.LogWarning("Pool de arrows vazio!");
        return null;
    }

    // VISUALIZAÇÃO (Gizmos)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    public void SetPaused(bool paused) => isPaused = paused;

    public void ApplyUpgrade(EffectType type, float value)
    {
        switch (type)
        {
            case EffectType.Damage: damage += value; break;
            case EffectType.AttackSpeed: attackSpeed -= value; break;
            case EffectType.Range: radius += value; break;
        }
        SaveInfo();
    }

    void SaveInfo()
    {
        if (isTowerRight)
        {
            PlayerPrefs.SetFloat("R.T. Damage", damage);
            PlayerPrefs.SetFloat("R.T. Range", radius);
            PlayerPrefs.SetFloat("R.T. Attack Speed", attackSpeed);
        }
        else
        {
            PlayerPrefs.SetFloat("L.T. Damage", damage);
            PlayerPrefs.SetFloat("L.T. Range", radius);
            PlayerPrefs.SetFloat("L.T. Attack Speed", attackSpeed);
        }
    }

    void LoadInfo()
    {
        if (isTowerRight)
        {
            damage = PlayerPrefs.GetFloat("R.T. Damage", damage);
            radius = PlayerPrefs.GetFloat("R.T. Range", radius);
            attackSpeed = PlayerPrefs.GetFloat("R.T. Attack Speed", attackSpeed);
        }
        else
        {
            damage = PlayerPrefs.GetFloat("L.T. Damage", damage);
            radius = PlayerPrefs.GetFloat("L.T. Range", radius);
            attackSpeed = PlayerPrefs.GetFloat("L.T. Attack Speed", attackSpeed);
        }
    }
}
