using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        WaitingToStart,
        Playing,
        Paused,
        GameOver
    }

    public GameState CurrentState { get; private set; }

    [Header("References")]
    [SerializeField] private WaveDirector waveDirector;
    [SerializeField] private SpawnEnemysManager spawnManager;
    [SerializeField] private PlayerLife playerLife;
    [SerializeField] private GateLife gateLife;

    int currentWave;

    public event Action<GameState> OnGameStateChanged;
    public UnityAction<bool> onPauseGame;
    public UnityAction gameOver;


    #region Unity Lifecycle

    void Awake()
    {
        PlayerPrefs.DeleteAll();

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        SetState(GameState.WaitingToStart);
        StartGame();
    }
    private void OnEnable()
    {
        playerLife.onPlayerDeath += GameOver;
        gateLife.onDestroyed += GameOver;
    }

    private void OnDisable()
    {
        playerLife.onPlayerDeath -= GameOver;
        gateLife.onDestroyed -= GameOver;
    }
    #endregion

    #region Game Flow Control

    /// <summary>
    /// Chamado no início do jogo ou restart.
    /// Inicia o WaveDirector, que controla o fluxo de inimigos.
    /// </summary>
    public void StartGame()
    {
        if (CurrentState == GameState.Playing)
            return;

        LoadInfo();

        SetState(GameState.Playing);

        switch (currentWave)
        {
            case > 0: StartGameFromSave(currentWave); break;
            default: waveDirector.StartDirector(); break;
        }
    }
    public void StartGameFromSave(int savedWave)
    {
        waveDirector.LoadWaveProgress(savedWave);
    }

    void LoadInfo()
    {
        currentWave = PlayerPrefs.GetInt("SavedWave", currentWave);
    }

    /// <summary>
    /// Chamado quando jogador pausa o jogo.
    /// Pausa o director e o spawn, sem perder estado.
    /// </summary>
    public void PauseGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        SetState(GameState.Paused);
        onPauseGame?.Invoke(true);

        waveDirector.PauseDirector();
        spawnManager.PauseSpawning();

        Time.timeScale = 0;
    }

    /// <summary>
    /// Chamado quando jogador retorna do pause.
    /// Continua spawn e director exatamente de onde parou.
    /// </summary>
    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused)
            return;

        Time.timeScale = 1;

        SetState(GameState.Playing);
        onPauseGame?.Invoke(false);

        waveDirector.ResumeDirector();
        spawnManager.ResumeSpawning();
    }

    /// <summary>
    /// Chamado quando jogador morre ou perde.
    /// Encerra completamente o sistema de spawn.
    /// </summary>
    public void GameOver()
    {
        if (CurrentState == GameState.GameOver)
            return;

        gameOver?.Invoke();

        SetState(GameState.GameOver);

        waveDirector.StopDirector();
        spawnManager.StopAllSpawning();
    }

    #endregion

    #region State

    void SetState(GameState newState)
    {
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }

    public bool IsPlaying()
    {
        return CurrentState == GameState.Playing;
    }

    public bool IsPaused()
    {
        return CurrentState == GameState.Paused;
    }

    #endregion

    #region Buttons

    public void SetPauseBtnState()
    {
        if (CurrentState == GameState.Playing)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }

    public void LoadGameAsync(string scene)
    {
        SceneManager.LoadSceneAsync(scene);
    }
    #endregion
}