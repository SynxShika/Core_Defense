using UnityEngine;

public class BuildState : IGameState
{
    private readonly GameManager _gm;

    public BuildState(GameManager gm)
    {
        _gm = gm;
    }

    public GameState Id => GameState.Build;

    public void Enter()
    {
        _gm.BuildTimeRemaining = _gm.BuildPhaseDuration;
        Time.timeScale = 1f;
    }

    public void Tick()
    {
        _gm.BuildTimeRemaining -= Time.deltaTime;
        if (_gm.BuildTimeRemaining <= 0f) _gm.ChangeState(GameState.Defend);
    }

    public void Exit()
    {
    }
}
