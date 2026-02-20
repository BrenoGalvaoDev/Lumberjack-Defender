using UnityEngine;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

public class WaveDirector : MonoBehaviour
{
    #region ENUMS

    public enum DirectorState
    {
        Relax,      // jogador está em perigo → reduz pressão
        BuildUp,    // tensão está subindo
        Peak,       // máxima pressão
        Cooldown    // recuperação após pico
    }

    #endregion

    #region REFERENCES

    [Header("Core References")]

    [SerializeField] private SpawnEnemysManager spawnManager;

    [SerializeField] private PlayerLife playerLife;

    [SerializeField] private GateLife gateLife;

    #endregion

    #region DIRECTOR STATE

    public DirectorState CurrentState { get; private set; }

    private bool directorRunning;
    private bool directorPaused;

    #endregion

    #region BUDGET SYSTEM

    [Header("Budget System")]

    [SerializeField] private float currentBudget;

    [SerializeField] private float baseMaxBudget = 20f;

    [SerializeField] private float maxBudgetIncreasePerWave = 5f;

    [SerializeField] private float stressThresholdHigh = 0.8f;

    [SerializeField] private float maxBudgetReductionMultiplier = 0.7f;

    [SerializeField] private int maxEnemiesPerWaveMultiplier = 10;

    private float maxBudget;

    [SerializeField] private float baseBudgetRate = 2f;

    private float currentBudgetRate;

    public float CurrentMaxBudget => maxBudget;

    public int CurrentWave { get; private set; }

    private int spawnedEnemiesThisWave;

    #endregion

    #region PERFORMANCE TRACKING

    [Header("Performance Tracking")]

    private float waveTimer;

    private float lastEnemyDeathTime;

    [SerializeField] int _aliveEnemies;
    public int AliveEnemies => _aliveEnemies;

    #endregion

    #region STRESS SYSTEM

    [Header("Stress System")]

    [Range(0, 1)]
    [SerializeField] private float stressLevel;

    [SerializeField] private float stressIncreaseRate = 0.05f;

    [SerializeField] private float stressDecreaseRate = 0.08f;

    [SerializeField] private float cooldownDuration = 5f;

    private float cooldownTimer;
    private bool inCooldown;

    private float accumulatedStress;

    #endregion

    #region EVENTS (NOVO - C# Avançado)

    public event Action<int> OnWaveCompleted;
    public event Action<DirectorState> OnStateChanged;

    #endregion

    #region UNITY

    private void Start()
    {
        InvokeRepeating(nameof(ForceInitialSpawnAsync), 1f, 3f); // Tenta spawn a cada 3s até sucesso
        inCooldown = false;
    }

    void Update()
    {
        if (!directorRunning) return;
        if (directorPaused) return;

        UpdateTimers();
        UpdateStress();
        HandleCooldown();

        if (!inCooldown)
        {
            UpdateDirectorState();
            GenerateBudget();
            TrySpawnEnemy();
        }
    }

    #endregion

    #region DIRECTOR CONTROL (CALLED BY GAMEMANAGER)

    public void StartDirector()
    {
        directorRunning = true;
        directorPaused = false;

        currentBudget += 5;
        stressLevel = 0;
        maxBudget = baseMaxBudget;
        CurrentWave = 0;
        spawnedEnemiesThisWave = 0;

        _aliveEnemies = 0;

        SetDirectorState(DirectorState.BuildUp);
    }

    public void PauseDirector()
    {
        directorPaused = true;
    }

    public void ResumeDirector()
    {
        directorPaused = false;
    }

    public void StopDirector()
    {
        directorRunning = false;
        directorPaused = true;
    }

    #endregion

    #region ENEMY EVENTS (CALLED BY SPAWNMANAGER)

    public void RegisterEnemy()
    {
        _aliveEnemies++;
    }

    public void UnregisterEnemy()
    {
        _aliveEnemies--;

        if (_aliveEnemies < 0)
            _aliveEnemies = 0;

        lastEnemyDeathTime = Time.time;

        if (_aliveEnemies == 0)
        {
            EnterCooldown();
        }
    }

    #endregion

    #region CORE LOGIC

    void UpdateTimers()
    {
        if (_aliveEnemies > 0)
        {
            waveTimer += Time.deltaTime;
            accumulatedStress += stressLevel * Time.deltaTime;
        }
    }

    void UpdateStress()
    {
        if (playerLife == null || gateLife == null) return;

        float playerHealthPercent = playerLife.CurrentHealth / playerLife.MaxHealth;
        float gateHealthPercent = gateLife.Life / gateLife.MaxLife;

        float dangerLevel = 1f - ((playerHealthPercent + gateHealthPercent) * 0.5f);

        if (dangerLevel > 0.5f)
        {
            stressLevel += stressIncreaseRate * Time.deltaTime;
        }
        else
        {
            stressLevel -= stressDecreaseRate * Time.deltaTime;
        }

        stressLevel = Mathf.Clamp01(stressLevel);
    }

    void UpdateDirectorState()
    {
        DirectorState newState = stressLevel switch
        {
            < 0.25f => DirectorState.Relax,
            < 0.5f => DirectorState.BuildUp,
            < 0.85f => DirectorState.Peak,
            _ => DirectorState.Cooldown
        };

        SetDirectorState(newState);
    }

    void SetDirectorState(DirectorState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;
        OnStateChanged?.Invoke(CurrentState);

        currentBudgetRate = newState switch
        {
            DirectorState.Relax => baseBudgetRate * 0.5f,
            DirectorState.BuildUp => baseBudgetRate * 1f,
            DirectorState.Peak => baseBudgetRate * 2f,
            DirectorState.Cooldown => baseBudgetRate * 0.3f,
            _ => baseBudgetRate
        };
    }

    void GenerateBudget()
    {
        currentBudget += currentBudgetRate * Time.deltaTime;
        currentBudget = Mathf.Clamp(currentBudget, 0, maxBudget);
    }

    async void TrySpawnEnemy()
    {
        if (!spawnManager.CanSpawn())
            return;

        // Limite adaptativo por onda
        int maxEnemiesThisWave = CurrentWave * maxEnemiesPerWaveMultiplier;
        if (spawnedEnemiesThisWave >= maxEnemiesThisWave)
            return;

        EnemyType type = ChooseEnemyType();
        int cost = spawnManager.GetEnemyCost(type);

        if (currentBudget < cost)
            return;

        bool spawned = await spawnManager.SpawnEnemyAsync(type);

        if (!spawned)
        {
            Debug.LogWarning("Spawn FAILED - pool vazio");
            return;
        }

        Debug.Log("Spawn SUCCESS");
        currentBudget -= cost;
        spawnedEnemiesThisWave++;
        RegisterEnemy();
    }

    #endregion

    #region ENEMY SELECTION

    EnemyType ChooseEnemyType()
    {
        return CurrentState switch
        {
            DirectorState.Relax => EnemyType.Normal,
            DirectorState.BuildUp => UnityEngine.Random.value < 0.8f ? EnemyType.Normal : EnemyType.Elite,
            DirectorState.Peak => UnityEngine.Random.value switch
            {
                < 0.6f => EnemyType.Normal,
                < 0.9f => EnemyType.Elite,
                _ => EnemyType.Boss
            },
            DirectorState.Cooldown => EnemyType.Normal,
            _ => EnemyType.Normal
        };
    }

    #endregion

    #region COOLDOWN LOGIC

    void HandleCooldown()
    {
        if (!inCooldown)
            return;

        cooldownTimer -= Time.deltaTime;

        if (cooldownTimer <= 0f)
        {
            inCooldown = false;
            SetDirectorState(DirectorState.BuildUp);
        }
    }

    void EnterCooldown()
    {
        inCooldown = true;
        cooldownTimer = cooldownDuration;

        // Lógica adaptativa de onda
        CurrentWave++;
        float waveDuration = Mathf.Max(waveTimer, 1f);
        float avgStress = accumulatedStress / waveDuration;

        // Progressão base
        maxBudget = Mathf.Min(baseMaxBudget + (CurrentWave * maxBudgetIncreasePerWave), 100f);

        // Adaptação por stress
        if (avgStress > stressThresholdHigh)
        {
            maxBudget *= maxBudgetReductionMultiplier;
            Debug.LogWarning($"Stress alto na onda {CurrentWave - 1} ({avgStress:F2})! MaxBudget reduzido para {maxBudget:F1}");
        }
        else
        {
            Debug.Log($"Onda {CurrentWave - 1} concluída. Avg Stress: {avgStress:F2}. Novo MaxBudget: {maxBudget:F1}");
        }

        spawnedEnemiesThisWave = 0;
        waveTimer = 0;
        accumulatedStress = 0;

        OnWaveCompleted?.Invoke(CurrentWave - 1);
        SetDirectorState(DirectorState.Cooldown);

        SaveInfo(); //Salva no player Prefs trocar depois para cloud
    }

    #endregion

    #region FORCE SPAWN

    private async Task<bool> ForceInitialSpawnAsync()
    {
        if (_aliveEnemies > 0 || currentBudget < spawnManager.GetEnemyCost(EnemyType.Normal)) return false;

        bool spawned = await spawnManager.SpawnEnemyAsync(EnemyType.Elite);

        if (!spawned) return false;

        currentBudget -= spawnManager.GetEnemyCost(EnemyType.Normal);
        spawnedEnemiesThisWave++;
        RegisterEnemy();
        CancelInvoke(nameof(ForceInitialSpawnAsync)); // Para após primeiro sucesso
        Debug.Log("Kickstart: Primeira onda iniciada!");
        return true;
    }


    #endregion

    #region SAVE/LOAD PROGRESS

    /// <summary>
    /// Carrega progresso salvo - inicia na wave especificada
    /// </summary>
    /// <param name="savedWave">Última wave completada (ex: 5 = inicia wave 6)</param>
    public void LoadWaveProgress(int savedWave)
    {
        if (directorRunning) return; // Já rodando

        CurrentWave = Mathf.Max(0, savedWave); // Garante >= 0

        // Recalcula maxBudget baseado na wave carregada
        maxBudget = Mathf.Min(baseMaxBudget + (CurrentWave * maxBudgetIncreasePerWave), 100f);

        // Reset estados para continuação
        currentBudget = baseMaxBudget * 0.5f; // 50% budget inicial
        stressLevel = 0.3f; // Stress moderado
        _aliveEnemies = 0;
        spawnedEnemiesThisWave = 0;
        waveTimer = 0;
        accumulatedStress = 0;
        inCooldown = false;

        directorRunning = true;
        directorPaused = false;
        SetDirectorState(DirectorState.BuildUp);

        Debug.Log($"WaveDirector carregado: Iniciando Wave {CurrentWave + 1} (salva: {savedWave}) | MaxBudget: {maxBudget:F1}");
    }

    /// <summary>
    /// Retorna wave atual para salvar
    /// </summary>
    public int GetCurrentWave()
    {
        return CurrentWave; // Wave COMPLETADA mais recente
    }
    void SaveInfo()
    {
        PlayerPrefs.SetInt("SavedWave", CurrentWave);
    }

    #endregion

    #region DEBUG

    public float GetBudget()
    {
        return currentBudget;
    }

    public float GetStress()
    {
        return stressLevel;
    }

    #endregion
}
