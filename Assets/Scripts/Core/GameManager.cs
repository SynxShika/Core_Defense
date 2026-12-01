using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Build,
    Defend,
    Victory,
    Defeat
}

public class GameManager : Singleton<GameManager>
{
    [Header("Run Settings")]
    [SerializeField] private int totalWaves = 10;
    [SerializeField] private float buildPhaseDuration = 20f;
    [SerializeField] private float playerRespawnDelay = 3f;

    public GameState State { get; private set; }
    public int Wave { get; private set; }
    public int TotalWaves => totalWaves;
    public float BuildTimeRemaining { get; set; }
    public float BuildPhaseDuration => buildPhaseDuration;
    public bool IsPaused { get; private set; }
    public CoreObjective Core { get; private set; }
    public PlayerController Player { get; private set; }

    public event Action<GameState> OnStateChanged;
    public event Action<int, int> OnWaveChanged;

    private readonly Dictionary<GameState, IGameState> _states = new Dictionary<GameState, IGameState>();
    private IGameState _current;
    private Vector3 _playerSpawnPoint;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;

        _states[GameState.Build] = new BuildState(this);
        _states[GameState.Defend] = new DefendState();
        _states[GameState.Victory] = new EndState(GameState.Victory);
        _states[GameState.Defeat] = new EndState(GameState.Defeat);

        ResetRun();
    }

    private void Update()
    {
        _current?.Tick();
    }

    public void RegisterCore(CoreObjective core)
    {
        Core = core;
        core.Health.OnDied += HandleCoreDestroyed;
    }

    public void RegisterPlayer(PlayerController player)
    {
        Player = player;
        _playerSpawnPoint = player.transform.position;
        player.Health.OnDied += HandlePlayerDied;
    }

    public void SetPaused(bool paused)
    {
        if (State == GameState.Victory || State == GameState.Defeat) return;

        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
    }

    public void SkipBuildPhase()
    {
        if (State == GameState.Build) ChangeState(GameState.Defend);
    }

    public void CompleteWave()
    {
        if (State != GameState.Defend) return;

        GameEvents.RaiseWaveCleared(Wave);

        if (Wave >= totalWaves)
        {
            ChangeState(GameState.Victory);
            return;
        }

        Wave++;
        OnWaveChanged?.Invoke(Wave, totalWaves);
        ChangeState(GameState.Build);
    }

    public void RestartGame()
    {
        StopAllCoroutines();
        ResetRun();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ChangeState(GameState newState)
    {
        _current?.Exit();

        State = newState;
        IsPaused = false;
        _current = _states[newState];
        _current.Enter();

        OnStateChanged?.Invoke(newState);
    }

    private void ResetRun()
    {
        Wave = 1;
        OnWaveChanged?.Invoke(Wave, totalWaves);
        ChangeState(GameState.Build);
    }

    private void HandleCoreDestroyed()
    {
        if (State == GameState.Victory || State == GameState.Defeat) return;
        ChangeState(GameState.Defeat);
    }

    private void HandlePlayerDied()
    {
        StartCoroutine(RespawnPlayer(Player));
    }

    private IEnumerator RespawnPlayer(PlayerController player)
    {
        player.gameObject.SetActive(false);
        yield return new WaitForSeconds(playerRespawnDelay);

        if (player == null) yield break;

        player.transform.position = _playerSpawnPoint;
        player.gameObject.SetActive(true);
        player.Health.Revive();
    }
}
